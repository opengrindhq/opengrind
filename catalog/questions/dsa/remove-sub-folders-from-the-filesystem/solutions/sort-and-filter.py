def remove_subfolders(folder: list[str]) -> list[str]:
    folder.sort()
    kept = []
    for path in folder:
        if kept:
            parent = kept[-1] + "/"  # the slash keeps /apple out of /app
            if path.startswith(parent):
                continue
        kept.append(path)
    return kept
