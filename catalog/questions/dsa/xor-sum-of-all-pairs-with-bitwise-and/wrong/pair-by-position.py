def xor_sum_of_and_pairs(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: only pairs the numbers that share a position, as if the two arrays were zipped together.
    result = 0
    for a, b in zip(arr1, arr2):
        product = a & b
        result ^= product
    return result
