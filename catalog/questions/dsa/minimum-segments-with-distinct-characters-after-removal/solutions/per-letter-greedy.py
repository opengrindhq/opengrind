def min_segments(s: str) -> int:
    best = None
    for letter in 'abcdefghijklmnopqrstuvwxyz':
        t = s.replace(letter, '')
        count = 0
        start = 0
        last = {}
        for i, ch in enumerate(t):
            if ch in last and last[ch] >= start:
                count += 1
                start = i
            last[ch] = i
        if t:
            count += 1
        if best is None or count < best:
            best = count
    return best
