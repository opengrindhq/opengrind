def count_positive_subsets(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    n = len(nums)

    def choose(start: int, left: int, sign: int) -> int:
        # left values are still to pick, all from position start onwards.
        if left == 0:
            return 1 if sign > 0 else 0
        ways = 0
        for i in range(start, n - left + 1):  # leave enough values for the rest
            value = nums[i]
            if value == 0:
                continue  # the product would be zero whatever else is picked
            next_sign = sign if value > 0 else -sign
            ways += choose(i + 1, left - 1, next_sign)
        return ways % MOD

    return choose(0, k, 1)
