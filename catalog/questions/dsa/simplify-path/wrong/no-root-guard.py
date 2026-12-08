def simplify_path(path: str) -> str:
    # Wrong on purpose: a double dot always removes a name, even when there is none left at the root.
    stack: list[str] = []
    for part in path.split("/"):
        if part in ("", "."):
            continue
        if part == "..":
            stack.pop()
        else:
            stack.append(part)
    return "/" + "/".join(stack)
