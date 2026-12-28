def max_packed_weight(arr: list[int], w1: int, w2: int) -> int:
    # Each entry is one packing, written as (weight in the first knapsack, weight in the second).
    packings = [(0, 0)]
    best = 0
    for x in arr:
        # Leaving x out keeps every packing on the list. Packing x adds new ones at the end.
        count = len(packings)
        for i in range(count):
            a, b = packings[i]
            if a + x <= w1:
                packings.append((a + x, b))
                best = max(best, a + b + x)
            if b + x <= w2:
                packings.append((a, b + x))
                best = max(best, a + b + x)
    return best
