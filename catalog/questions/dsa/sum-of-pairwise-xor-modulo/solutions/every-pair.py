def sum_pairwise_xor_modulo(arr1: list[int], arr2: list[int]) -> int:
    MOD = 10**9 + 7
    total = 0
    for x in arr1:
        for y in arr2:
            xored = x ^ y  # a 1 in every place where the two numbers differ
            total += xored
    return total % MOD
