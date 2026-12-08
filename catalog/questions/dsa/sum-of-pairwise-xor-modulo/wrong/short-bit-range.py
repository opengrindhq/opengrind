def sum_pairwise_xor_modulo(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: the loop stops at bit 28, so bit 29 is never counted.
    MOD = 10**9 + 7
    n = len(arr1)
    total = 0
    for b in range(29):
        ones1 = sum((x >> b) & 1 for x in arr1)
        ones2 = sum((y >> b) & 1 for y in arr2)
        differing = ones1 * (n - ones2) + (n - ones1) * ones2
        total = (total + differing * (1 << b)) % MOD
    return total
