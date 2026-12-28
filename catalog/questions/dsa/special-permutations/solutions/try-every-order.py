from itertools import permutations


def special_perm(nums: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    total = 0
    for order in permutations(nums):
        special = True
        for at in range(n - 1):
            a, b = order[at], order[at + 1]
            if a % b != 0 and b % a != 0:
                special = False
                break
        if special:
            total += 1
    return total % MOD
