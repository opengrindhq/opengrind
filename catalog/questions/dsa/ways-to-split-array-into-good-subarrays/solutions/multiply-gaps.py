def number_of_good_subarray_splits(nums: list[int]) -> int:
    MOD = 10**9 + 7
    answer = 0
    last_one = -1
    for i, value in enumerate(nums):
        if value == 1:
            if last_one == -1:
                answer = 1
            else:
                # The piece holding this 1 can start at any place after the last 1.
                places = i - last_one
                answer = answer * places % MOD
            last_one = i
    return answer
