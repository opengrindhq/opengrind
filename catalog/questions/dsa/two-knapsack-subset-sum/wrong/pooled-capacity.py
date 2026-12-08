def max_packed_weight(arr: list[int], w1: int, w2: int) -> int:
    # Wrong on purpose: treats both knapsacks as one bag of capacity w1 + w2.
    cap = w1 + w2
    reach = [False] * (cap + 1)
    reach[0] = True
    for x in arr:
        for s in range(cap, x - 1, -1):
            if reach[s - x]:
                reach[s] = True
    return max(s for s in range(cap + 1) if reach[s])
