def min_cost(nums: list[int], k: int) -> int:
    n = len(nums)
    best = float("inf")
    # Bit i of `cuts` says whether to cut after position i, so counting up tries every way to cut.
    for cuts in range(1 << (n - 1)):
        pieces = []
        prices = []
        start = 0
        for end in range(n):
            if end == n - 1 or (cuts >> end) & 1:
                piece = nums[start:end + 1]
                repeated = sum(piece.count(v) > 1 for v in piece)
                pieces.append(piece)
                prices.append(k + repeated)
                start = end + 1
        cost = sum(prices)
        best = min(best, cost)
    return best
