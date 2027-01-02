def maximum_length(s: str) -> int:
    n = len(s)
    # For each letter, the three longest blocks seen so far, longest first.
    tops = {}
    start = 0
    while start < n:
        letter = s[start]
        end = start
        while end < n and s[end] == letter:
            end += 1
        length = end - start
        top = tops.setdefault(letter, [0, 0, 0])
        top.append(length)
        top.sort(reverse=True)
        del top[3:]
        start = end
    best = -1
    for letter, (longest, second, third) in tops.items():
        # Three copies in one block, two and one, or one in each of three blocks.
        for k in (longest - 2, min(longest - 1, second), third):
            if k >= 1:
                best = max(best, k)
    return best
