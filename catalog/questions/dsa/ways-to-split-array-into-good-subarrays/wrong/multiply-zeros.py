def number_of_good_subarray_splits(nums: list[int]) -> int:
    # Wrong on purpose: it multiplies by the zeros between two 1s, not by the places to cut.
    MOD = 10**9 + 7
    answer = 0
    last_one = -1
    for i, value in enumerate(nums):
        if value == 1:
            if last_one == -1:
                answer = 1
            else:
                zeros = i - last_one - 1
                answer = answer * zeros % MOD
            last_one = i
    return answer
