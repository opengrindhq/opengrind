MOD = 10**9 + 7


def total_strength(strength: list[int]) -> int:
    total = 0
    n = len(strength)
    for start in range(n):
        weakest = strength[start]
        run_sum = 0
        for end in range(start, n):
            run_sum += strength[end]
            weakest = min(weakest, strength[end])
            score = weakest * run_sum
            total += score
    return total % MOD
