def max_sum(grid: list[list[int]], limits: list[int], k: int) -> int:
    offers = []
    for row, limit in zip(grid, limits):
        if limit:
            offers.extend(sorted(row, reverse=True)[:limit])
    offers.sort(reverse=True)
    return sum(offers[:k])
