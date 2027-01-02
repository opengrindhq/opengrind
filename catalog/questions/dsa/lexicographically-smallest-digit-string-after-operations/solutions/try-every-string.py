def find_lex_smallest_string(s: str, a: int, b: int) -> str:
    n = len(s)
    found = [s]
    seen = {s}
    best = s
    front = 0
    while front < len(found):
        cur = found[front]
        front += 1
        if cur < best:
            best = cur
        added = ''.join(str((int(d) + a) % 10) if i % 2 == 1 else d for i, d in enumerate(cur))
        turned = cur[n - b:] + cur[:n - b]
        for made in (added, turned):
            if made not in seen:
                seen.add(made)
                found.append(made)
    return best
