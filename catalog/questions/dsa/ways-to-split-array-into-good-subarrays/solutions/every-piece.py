def number_of_good_subarray_splits(nums: list[int]) -> int:
    MOD = 10**9 + 7
    pieces = []
    ways = 0

    def cut_from(start: int) -> None:
        nonlocal ways
        if start == len(nums):
            ways += 1
            return
        ones = 0
        for end in range(start, len(nums)):
            ones += nums[end]
            if ones == 2:
                break
            if ones == 1:
                # This piece holds one 1, so it may end here. Then cut the rest in every way.
                pieces.append(nums[start:end + 1])
                cut_from(end + 1)
                pieces.pop()

    cut_from(0)
    return ways % MOD
