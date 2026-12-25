def at_most(s: str, limit: int) -> int:
    if limit <= 0:
        return 0
    counts = {}
    left = 0
    total = 0
    for right, ch in enumerate(s):
        counts[ch] = counts.get(ch, 0) + 1
        while len(counts) > limit:
            out = s[left]
            counts[out] -= 1
            if counts[out] == 0:
                del counts[out]
            left += 1
        width = right - left + 1  # every start from left to right fits
        total += width
    return total


def count_k_distinct(s: str, k: int) -> int:
    at_most_k = at_most(s, k)
    fewer = at_most(s, k - 1)
    return at_most_k - fewer
