def min_reverse_cost(words: list[str], costs: list[int]) -> int:
    # Wrong on purpose: keep each word when it fits, and reverse only when keeping it fails.
    total = 0
    prev = words[0]
    for i in range(1, len(words)):
        if words[i] >= prev:
            prev = words[i]
        elif words[i][::-1] >= prev:
            total += costs[i]
            prev = words[i][::-1]
        else:
            return -1
    return total
