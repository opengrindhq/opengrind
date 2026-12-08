def number_of_good_subarray_splits(nums: list[int]) -> int:
    MOD = 10**9 + 7
    answer = 0
    last_one = -1
    for i, value in enumerate(nums):
        if value == 1:
            # The cut before this 1 can fall at any of the places since the last 1.
            answer = 1 if last_one == -1 else answer * (i - last_one) % MOD
            last_one = i
    return answer
