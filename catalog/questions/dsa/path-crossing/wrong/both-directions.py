def is_path_crossing(path: str) -> bool:
    # Wrong on purpose: having both opposite directions is treated as a crossing.
    return ("N" in path and "S" in path) or ("E" in path and "W" in path)
