def unique_flavors_after_sharing(candies: list[int], k: int) -> int:
    kept = {}
    for c in candies:
        kept[c] = kept.get(c, 0) + 1
    distinct = len(kept)
    # Give away the first k candies.
    for i in range(k):
        c = candies[i]
        kept[c] -= 1
        if kept[c] == 0:
            distinct -= 1
    best = distinct
    for start in range(1, len(candies) - k + 1):
        back = candies[start - 1]
        if kept[back] == 0:
            distinct += 1
        kept[back] += 1
        front = candies[start + k - 1]
        kept[front] -= 1
        if kept[front] == 0:
            distinct -= 1
        best = max(best, distinct)
    return best
