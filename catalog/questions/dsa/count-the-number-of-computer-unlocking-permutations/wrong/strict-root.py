def count_unlocking_permutations(complexity: list[int]) -> int:
    # Wrong on purpose: only a strictly lower complexity counts as a blocker, so ties pass.
    MOD = 10**9 + 7
    for i in range(1, len(complexity)):
        if complexity[i] < complexity[0]:
            return 0
    result = 1
    for k in range(2, len(complexity)):
        result = result * k % MOD
    return result
