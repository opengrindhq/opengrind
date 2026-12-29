def min_increment_operations(nums: list[int], k: int) -> int:
    n = len(nums)
    # best[i]: the least total when entry i is picked and every run of three before it already has a pick.
    # Picking an entry means raising it to exactly k, or leaving it alone if it is there already.
    best = [0] * n
    for i in range(n):
        cost = max(0, k - nums[i])
        if i <= 2:
            total = cost  # no run of three fits before i, so no earlier pick is needed
        else:
            cheapest = min(best[i - 3], best[i - 2], best[i - 1])
            total = cheapest + cost
        best[i] = total
    # The last run of three needs a pick too, so the last pick is in one of the last three places.
    answer = min(best[n - 3], best[n - 2], best[n - 1])
    return answer
