def remove_invalid_parentheses(s: str) -> list[str]:
    spots = [i for i, c in enumerate(s) if c in "()"]
    best = len(s) + 1
    found = set()
    for mask in range(1 << len(spots)):
        drop = {spots[j] for j in range(len(spots)) if mask >> j & 1}
        if len(drop) > best:
            continue
        kept = "".join(c for i, c in enumerate(s) if i not in drop)
        depth = 0
        valid = True
        for c in kept:
            if c == "(":
                depth += 1
            elif c == ")":
                depth -= 1
                if depth < 0:
                    valid = False
                    break
        if not valid or depth != 0:
            continue
        if len(drop) < best:
            best = len(drop)
            found = set()
        found.add(kept)
    return list(found)
