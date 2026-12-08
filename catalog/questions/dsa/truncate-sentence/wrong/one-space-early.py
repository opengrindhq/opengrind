def truncate_sentence(s: str, k: int) -> str:
    # Wrong on purpose: stops at the space before the k-th one, so it keeps one word too few.
    count = 0
    for i, ch in enumerate(s):
        if ch == " ":
            count += 1
            if count == k - 1:
                return s[:i]
    return s
