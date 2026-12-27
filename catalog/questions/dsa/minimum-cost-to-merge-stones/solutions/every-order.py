def merge_stones(stones: list[int], k: int) -> int:
    n = len(stones)
    if (n - 1) % (k - 1):
        return -1
    if n == 1:
        return 0
    cheapest = None
    for start in range(n - k + 1):  # the k neighbouring piles merged first
        move = sum(stones[start:start + k])
        row = stones[:start] + [move] + stones[start + k:]
        cost = move + merge_stones(row, k)
        if cheapest is None or cost < cheapest:
            cheapest = cost
    return cheapest
