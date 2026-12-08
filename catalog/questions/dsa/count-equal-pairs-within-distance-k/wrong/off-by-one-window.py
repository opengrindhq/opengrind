def count_equal_pairs(code: list[int], k: int) -> int:
    # Wrong on purpose: the position k steps back leaves the window one step too early, so pairs exactly k apart are missed.
    counts = {}
    total = 0
    for j, value in enumerate(code):
        if j - k >= 0:
            back = code[j - k]
            counts[back] = counts.get(back, 0) - 1
        total += counts.get(value, 0)
        counts[value] = counts.get(value, 0) + 1
    return total
