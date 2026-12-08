def min_replacements(s: str) -> int:
    out = []
    changes = 0
    for i, ch in enumerate(s):
        if ch in out[-2:]:
            changes += 1
            blocked = set(out[-2:]) | set(s[i + 1:i + 3])
            ch = next(c for c in 'abcdefghijklmnopqrstuvwxyz' if c not in blocked)
        out.append(ch)
    return changes
