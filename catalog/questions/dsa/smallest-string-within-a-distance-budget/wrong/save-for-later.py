def get_smallest_string(s, k):
    # Wrong on purpose: leaves a letter that can't become a as it is, and keeps the budget for later letters.
    out = []
    for ch in s:
        down = ord(ch) - ord("a")
        up = 26 - down
        cost = min(down, up)
        if cost <= k:
            out.append("a")
            k -= cost
        else:
            out.append(ch)
    return "".join(out)
