def max_sum_two_no_overlap(nums: list[int], first_len: int, second_len: int) -> int:
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)

    best = float("-inf")
    # The run of length a comes first and the run of length b later: one sweep for each order.
    for a, b in ((first_len, second_len), (second_len, first_len)):
        best_a = float("-inf")
        for s in range(a, n - b + 1):
            # The later run starts at s, so the run of length a that ends just before s is now available.
            earlier = prefix[s] - prefix[s - a]
            best_a = max(best_a, earlier)
            later = prefix[s + b] - prefix[s]
            total = best_a + later
            best = max(best, total)
    return int(best)
