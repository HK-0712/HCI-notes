r"""
Python script to convert all .pptx files to .pdf using COM automation (pywin32).
Requirements:
  - Windows
  - Microsoft PowerPoint installed
  - pip install pywin32

Usage:
  python convert-pptx-to-pdf.py --src "C:\Users\user\Desktop\HCI notes\PPT" --out "C:\path\to\out" --recurse

This script uses the same PowerPoint COM SaveAs method with file format code 32 for PDF.
"""
from __future__ import annotations
import argparse
import glob
import os
from pathlib import Path
try:
    from win32com.client import Dispatch
except Exception as e:
    Dispatch = None


def convert_folder(src: Path, out: Path = None, recurse: bool = False):
    if out is None:
        out = src
    if not out.exists():
        out.mkdir(parents=True, exist_ok=True)
    pattern = "**/*.pptx" if recurse else "*.pptx"
    files = list(src.glob(pattern))
    if not files:
        print(f"No pptx files found in {src}")
        return
    if Dispatch is None:
        raise RuntimeError("pywin32 not installed. Run: pip install pywin32")
    ppt = Dispatch("PowerPoint.Application")
    ppt.Visible = 1
    for f in files:
        try:
            print(f"Converting {f} ...")
            # Presentations.Open(FileName, ReadOnly, Untitled, WithWindow)
            pres = ppt.Presentations.Open(str(f.resolve()), True, False, False)
            pdf_path = out / (f.stem + ".pdf")
            pres.SaveAs(str(pdf_path), 32)
            pres.Close()
            print(f"Saved: {pdf_path}")
        except Exception as e:
            print(f"Failed to convert {f}: {e}")
    ppt.Quit()


def main():
    parser = argparse.ArgumentParser(description="Convert all PPTX to PDF using PowerPoint COM")
    parser.add_argument("--src", required=False, default=r"C:\Users\user\Desktop\HCI notes\PPT",
                        help="Source folder containing PPTX files (default to workspace PPT folder)")
    parser.add_argument("--out", required=False, default="",
                        help="Output folder to put pdfs (default to source folder)")
    parser.add_argument("--recurse", action="store_true", help="Search subfolders for pptx files")
    args = parser.parse_args()
    src = Path(args.src)
    out = Path(args.out) if args.out else None
    if not src.exists():
        print(f"Source folder does not exist: {src}")
        return
    convert_folder(src, out, args.recurse)


if __name__ == '__main__':
    main()
