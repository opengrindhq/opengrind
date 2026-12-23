def remove_subfolders(folder: list[str]) -> list[str]:
    kept = []
    for i, path in enumerate(folder):
        inside = False
        for j, other in enumerate(folder):
            if path.startswith(other + "/"):
                inside = True
                break
        if not inside:
            kept.append(path)
    return kept
