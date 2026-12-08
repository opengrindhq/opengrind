def max_sum_two_no_overlap(nums: list[int], first_len: int, second_len: int) -> int:
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)

    def best_in_order(a: int, b: int) -> int:
        # The run of length a comes first, the run of length b starts at s, and s is at least a.
        best_a = float("-inf")
        best = float("-inf")
        for s in range(a, n - b + 1):
            # The run of length a that ends just before s is now available.
            best_a = max(best_a, prefix[s] - prefix[s - a])
            best = max(best, best_a + prefix[s + b] - prefix[s])
        return best

    return int(max(best_in_order(first_len, second_len), best_in_order(second_len, first_len)))
