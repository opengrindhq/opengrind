def simplify_path(path: str) -> str:
    # Wrong on purpose: any part that starts with two dots is taken as a move up.
    stack: list[str] = []
    parts = path.split("/")
    for part in parts:
        if part in ("", "."):
            continue
        if part.startswith(".."):
            if stack:
                stack.pop()
        else:
            stack.append(part)
    return "/" + "/".join(stack)
