def digit_sum(s: str, k: int) -> str:
    # Wrong on purpose: only full chunks are summed, so a short last chunk disappears.
    while len(s) > k:
        s = "".join(str(sum(int(c) for c in s[i:i + k])) for i in range(0, len(s) - k + 1, k))
    return s
