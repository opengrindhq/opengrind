def total_fruit(fruits: list[int]) -> int:
    n = len(fruits)
    best = 0
    for start in range(n):
        kinds = set()
        for right in range(start, n):
            kinds.add(fruits[right])
            if len(kinds) > 2:
                break
            length = right - start + 1
            best = max(best, length)
    return best
