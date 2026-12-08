def min_remove_to_make_valid(s: str) -> str:
    brackets = [i for i, c in enumerate(s) if c in "()"]
    best = None  # (number removed, resulting string)
    for mask in range(1 << len(brackets)):
        drop = {brackets[b] for b in range(len(brackets)) if mask >> b & 1}
        if best is not None and len(drop) >= best[0]:
            continue
        kept = [c for i, c in enumerate(s) if i not in drop]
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
        if valid and depth == 0:
            best = (len(drop), "".join(kept))
    return best[1]
