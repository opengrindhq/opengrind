def count_equal_pairs(code: list[int], k: int) -> int:
    counts = {}
    total = 0
    for j, value in enumerate(code):
        gone = j - k - 1  # the position that has just become too far back
        if gone >= 0:
            old = code[gone]
            counts[old] -= 1
        partners = counts.get(value, 0)
        total += partners
        counts[value] = partners + 1
    return total
