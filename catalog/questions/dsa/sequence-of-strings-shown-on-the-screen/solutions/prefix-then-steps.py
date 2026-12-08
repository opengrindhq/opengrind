def string_sequence(target: str) -> list[str]:
    out = []
    for i, c in enumerate(target):
        prefix = target[:i]
        # Key 1 gives a; each Key 2 press moves the new letter one step on.
        for j in range(ord(c) - ord("a") + 1):
            out.append(prefix + chr(ord("a") + j))
    return out
