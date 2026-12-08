def number_of_good_subarray_splits(nums: list[int]) -> int:
    # Wrong on purpose: the product of the gaps is never reduced modulo 10^9 + 7.
    answer = 0
    last_one = -1
    for i, value in enumerate(nums):
        if value == 1:
            answer = 1 if last_one == -1 else answer * (i - last_one)
            last_one = i
    return answer
