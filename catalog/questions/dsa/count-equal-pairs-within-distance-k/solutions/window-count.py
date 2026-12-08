def count_equal_pairs(code: list[int], k: int) -> int:
    counts = {}
    total = 0
    for j, value in enumerate(code):
        if j - k - 1 >= 0:
            old = code[j - k - 1]
            counts[old] -= 1
        total += counts.get(value, 0)
        counts[value] = counts.get(value, 0) + 1
    return total
