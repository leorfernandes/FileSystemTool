# File System Tool

## What it does
Given a directory path and an output path, the system scans and reports on the files inside. It saves the information in JSON files for further use or consultation. 

## Why it exists
This tool can easily detect, scan, and report hundred of files inside a path, and return its list in a comprehensive and detailed JSON file. It makes a perfect tool for taking information snapshots of a folder or used as an item scanner. Its use is flexible and variable, and can range from document identification for reports, for history check, or even as a modding tool to identify possible modules.

## Benefits
This system showrd an significant increase in speed for detecting and listing files, scanning 8 files in 0.077s in comparison with the ~1.5 min manual entry per file when tested.

## Features
- List all files in a given path
- Shows each file's name, extension, size, creation date, and last modified date.
- Basic summary at the end (total files, total directories, total items, and total size)
- Save the information in two separated JSON file outputs (directoryContents.json, directorySummary.json)
- Handle errors

## Usage
In a terminal from the system folder, run
```
dotnet run -- C:\Users\Leo\Documents\FolderToScan C:\Users\Leo\Documents\Output
```
Arguments:
- First Path: The folder you want to scan
- Second Path: The folder you want the JSON output

## Example Screenshot
![Console Screenshot](./media/screenshot.png)


## Limitations / Out of scope
- Recursive subdirectory scanning
- Moving or deleting files
- GUI or web interface
- Filtering or sorting
- Does not calculate folder content size.