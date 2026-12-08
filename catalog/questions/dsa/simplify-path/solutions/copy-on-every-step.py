def simplify_path(path: str) -> str:
    names: list[str] = []
    for part in path.split("/"):
        if part in ("", "."):
            continue
        if part == "..":
            names = names[:-1]
        else:
            names = names + [part]
    return "/" + "/".join(names)
