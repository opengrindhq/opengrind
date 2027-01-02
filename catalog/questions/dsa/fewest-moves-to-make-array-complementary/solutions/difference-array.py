def min_moves(nums: list[int], limit: int) -> int:
    n = len(nums)
    pairs = n // 2
    # gain[t] is the change in how many pairs can make total t with one move; exact[t] counts pairs that make t now.
    gain = [0] * (2 * limit + 2)
    exact = [0] * (2 * limit + 2)
    for i in range(pairs):
        low, high = sorted((nums[i], nums[n - 1 - i]))
        now = low + high
        first = low + 1  # the lowest total one move can make
        last = high + limit  # the highest
        gain[first] += 1
        gain[last + 1] -= 1
        exact[now] += 1
    most = 2 * pairs  # two moves for every pair
    best = most
    reachable = 0
    for total in range(2, 2 * limit + 1):
        reachable += gain[total]
        # A pair that can make the total saves one move, and a pair that makes it now saves one more.
        cost = most - reachable - exact[total]
        best = min(best, cost)
    return best
