def unique_flavors_after_sharing(candies: list[int], k: int) -> int:
    best = 0
    for start in range(len(candies) - k + 1):
        kept = candies[:start] + candies[start + k:]
        best = max(best, len(set(kept)))
    return best
