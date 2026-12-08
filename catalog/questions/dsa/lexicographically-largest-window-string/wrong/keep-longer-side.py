def largest_window_string(s: str) -> str:
    # Wrong on purpose: take the leftmost largest letter, then keep the longer side (ties keep the left).
    l, r = 0, len(s) - 1
    out = []
    while l <= r:
        top = max(s[l:r + 1])
        i = s.index(top, l)
        out.append(top)
        if i - l >= r - i:
            r = i - 1
        else:
            l = i + 1
    return ''.join(out)
