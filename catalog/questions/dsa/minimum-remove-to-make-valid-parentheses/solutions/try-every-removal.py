def min_remove_to_make_valid(s: str) -> str:
    brackets = [i for i, c in enumerate(s) if c in "()"]
    fewest = len(brackets) + 1  # more than there are, so the first valid string always beats it
    best = ""
    for mask in range(1 << len(brackets)):
        drop = {brackets[b] for b in range(len(brackets)) if mask >> b & 1}
        removed = len(drop)
        if removed >= fewest:
            continue
        kept = "".join(c for i, c in enumerate(s) if i not in drop)
        depth = 0
        for c in kept:
            if c == "(":
                depth += 1
            elif c == ")":
                depth -= 1
                if depth < 0:  # a closing bracket with nothing open before it
                    break
        if depth == 0:
            fewest = removed
            best = kept
    return best
