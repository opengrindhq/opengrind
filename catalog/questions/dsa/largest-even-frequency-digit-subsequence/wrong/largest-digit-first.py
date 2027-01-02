def largest_even_subsequence(digits: str) -> str:
    # Wrong on purpose: for each place, take the largest digit that can still be completed,
    # ignoring that a longer number is always larger.
    n = len(digits)
    last = [-1] * 10
    for i, ch in enumerate(digits):
        last[ord(ch) - 48] = i
    out = []
    p = 0
    odd = 0
    while True:
        pick = None
        for d in range(9, -1, -1):
            if not out and d == 0:
                continue
            q = digits.find(str(d), p)
            if q < 0:
                continue
            new_odd = odd ^ (1 << d)
            if all(last[e] > q for e in range(10) if (new_odd >> e) & 1):
                pick = (d, q, new_odd)
                break
        if pick is None:
            break
        d, q, odd = pick
        out.append(str(d))
        p = q + 1
    return "".join(out) if out else "0"
