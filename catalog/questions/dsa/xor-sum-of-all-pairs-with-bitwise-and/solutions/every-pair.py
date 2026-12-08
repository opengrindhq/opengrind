def xor_sum_of_and_pairs(arr1: list[int], arr2: list[int]) -> int:
    result = 0
    for a in arr1:
        for b in arr2:
            result ^= a & b
    return result
