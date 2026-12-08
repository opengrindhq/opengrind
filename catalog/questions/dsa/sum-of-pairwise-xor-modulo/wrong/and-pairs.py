def sum_pairwise_xor_modulo(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: counts pairs where both numbers have the bit set (AND), not where they differ.
    MOD = 10**9 + 7
    total = 0
    for b in range(31):
        ones1 = sum((x >> b) & 1 for x in arr1)
        ones2 = sum((y >> b) & 1 for y in arr2)
        total = (total + ones1 * ones2 * (1 << b)) % MOD
    return total
