def min_replacements(s: str) -> int:
    n = len(s)
    out = []
    changes = 0
    for i in range(n):
        ch = s[i]
        prev1 = out[i - 1] if i >= 1 else ''
        prev2 = out[i - 2] if i >= 2 else ''
        if ch == prev1 or ch == prev2:
            changes += 1
            next1 = s[i + 1] if i + 1 < n else ''
            next2 = s[i + 2] if i + 2 < n else ''
            pick = 'a'
            while pick in (prev1, prev2, next1, next2):
                pick = chr(ord(pick) + 1)
            ch = pick
        out.append(ch)
    return changes
