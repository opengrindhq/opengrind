def total_fruit(fruits: list[int]) -> int:
    counts = {}
    left = 0
    best = 0
    for right, kind in enumerate(fruits):
        counts[kind] = counts.get(kind, 0) + 1
        while len(counts) > 2:
            gone = fruits[left]
            counts[gone] -= 1
            if counts[gone] == 0:
                del counts[gone]
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
