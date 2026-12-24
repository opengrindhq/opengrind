def simplify_path(path: str) -> str:
    names: list[str] = []
    parts = path.split("/")
    for part in parts:
        if part in ("", "."):
            continue
        if part == "..":
            names = names[:-1]  # a new list without the last name; at the root it stays empty
        else:
            names = names + [part]  # a new list with this name at the end
    return "/" + "/".join(names)
