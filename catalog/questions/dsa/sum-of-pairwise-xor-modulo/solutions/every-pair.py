def sum_pairwise_xor_modulo(arr1: list[int], arr2: list[int]) -> int:
    total = 0
    for x in arr1:
        for y in arr2:
            total += x ^ y
    return total % (10**9 + 7)
