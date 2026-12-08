def sum_pairwise_xor_modulo(arr1: list[int], arr2: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr1)
    total = 0
    for b in range(31):
        ones1 = sum((x >> b) & 1 for x in arr1)
        ones2 = sum((y >> b) & 1 for y in arr2)
        # A pair differs at this bit when exactly one of the two numbers has it set.
        differing = ones1 * (n - ones2) + (n - ones1) * ones2
        total = (total + differing * (1 << b)) % MOD
    return total
