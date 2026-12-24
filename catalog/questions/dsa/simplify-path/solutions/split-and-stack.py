def simplify_path(path: str) -> str:
    stack: list[str] = []  # the names kept so far, the newest on top
    parts = path.split("/")
    for part in parts:
        if part in ("", "."):
            continue
        if part == "..":
            if stack:  # an empty stack is the root, and nothing is above it
                stack.pop()
        else:
            stack.append(part)
    return "/" + "/".join(stack)
