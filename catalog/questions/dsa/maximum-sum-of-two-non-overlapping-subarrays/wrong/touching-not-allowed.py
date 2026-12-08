def max_sum_two_no_overlap(nums: list[int], first_len: int, second_len: int) -> int:
    # Wrong on purpose: the two runs must leave at least one position between them.
    n = len(nums)
    prefix = [0]
    for v in nums:
        prefix.append(prefix[-1] + v)

    def best_in_order(a: int, b: int) -> float:
        best_a = float("-inf")
        best = float("-inf")
        for s in range(a + 1, n - b + 1):
            best_a = max(best_a, prefix[s - 1] - prefix[s - 1 - a])
            best = max(best, best_a + prefix[s + b] - prefix[s])
        return best

    return int(max(0, best_in_order(first_len, second_len), best_in_order(second_len, first_len)))
