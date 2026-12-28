def minimum_cost(nums: list[int], k: int, dist: int) -> int:
    # Piece 1 always starts at 0. The other k - 1 starts lie in one window of dist + 1 positions,
    # so each window needs the sum of its k - 1 cheapest costs.
    n = len(nums)
    size = n - 1
    need = k - 1
    # Positions 1 to n - 1 in cost order. Each gets a fixed place, 1 for the cheapest.
    order = sorted((nums[i], i) for i in range(1, n))
    place = [0] * n
    for p, (value, i) in enumerate(order, 1):
        place[i] = p

    # A Fenwick tree over the places: for each block, how many of its positions are in the window, and their cost.
    inside = [0] * (size + 1)
    worth = [0] * (size + 1)

    def change(i: int, sign: int) -> None:
        j = place[i]
        while j <= size:
            inside[j] += sign
            worth[j] += sign * nums[i]
            j += j & -j

    top = 1  # the biggest power of two that is at most size
    while top * 2 <= size:
        top *= 2

    for i in range(1, dist + 1):
        change(i, 1)
    best = None
    for left in range(1, n - dist):
        right = left + dist
        if left > 1:
            gone = left - 1
            change(gone, -1)
        change(right, 1)
        # Walk down the tree to add up the cheapest `need` costs in the window.
        pos, missing, cost = 0, need, 0
        step = top
        while step:
            nxt = pos + step
            if nxt <= size and inside[nxt] <= missing:
                pos = nxt
                missing -= inside[nxt]
                cost += worth[nxt]
            step //= 2
        if best is None or cost < best:
            best = cost
    total = nums[0] + best
    return total
