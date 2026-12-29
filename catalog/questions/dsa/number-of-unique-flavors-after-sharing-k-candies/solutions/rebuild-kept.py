def unique_flavors_after_sharing(candies: list[int], k: int) -> int:
    best = 0
    for start in range(len(candies) - k + 1):
        # Candies start to stop - 1 are given away.
        stop = start + k
        flavors = set(candies[:start] + candies[stop:])
        distinct = len(flavors)
        best = max(best, distinct)
    return best
