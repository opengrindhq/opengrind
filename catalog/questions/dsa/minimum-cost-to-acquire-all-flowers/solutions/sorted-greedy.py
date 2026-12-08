def min_cost(flowers: list[int]) -> int:
    types = sorted(flowers)
    purchases = 0
    i = 0
    while i < len(types):
        purchases += 1
        reach = types[i] + 4
        while i < len(types) and types[i] <= reach:
            i += 1
    return purchases
