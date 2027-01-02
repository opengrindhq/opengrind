def min_moves(nums: list[int], k: int, max_changes: int) -> int:
    n = len(nums)
    created = min(k, max_changes)
    best = float("inf")
    for a in range(n):
        # A one already in the row costs its distance to a. A created one costs 2: create it beside a, slide it in.
        distances = [abs(i - a) for i in range(n)]
        prices = sorted([distances[i] for i in range(n) if nums[i] == 1] + [2] * created)
        total = sum(prices[:k])
        best = min(best, total)
    return best
