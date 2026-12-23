def max_sum_two_no_overlap(nums: list[int], first_len: int, second_len: int) -> int:
    # Wrong on purpose: only the arrangement with the first-length run before the second-length run is tried.
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)
    best_a = float("-inf")
    best = float("-inf")
    for s in range(first_len, n - second_len + 1):
        earlier = prefix[s] - prefix[s - first_len]
        best_a = max(best_a, earlier)
        later = prefix[s + second_len] - prefix[s]
        total = best_a + later
        best = max(best, total)
    return int(best)
