def count_unlocking_permutations(complexity: list[int]) -> int:
    MOD = 10**9 + 7
    for i in range(1, len(complexity)):
        if complexity[i] <= complexity[0]:
            return 0
    result = 1
    for k in range(2, len(complexity)):
        after = result  # orders for the others, once one of the k is unlocked
        result = k * after % MOD
    return result
