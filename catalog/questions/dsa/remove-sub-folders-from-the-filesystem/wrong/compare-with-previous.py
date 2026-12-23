def remove_subfolders(folder: list[str]) -> list[str]:
    folder.sort()
    kept = []
    previous = None
    for path in folder:
        if previous is None or not path.startswith(previous + "/"):
            kept.append(path)
        previous = path
    return kept
