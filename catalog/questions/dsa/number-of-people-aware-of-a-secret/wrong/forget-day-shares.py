MOD = 10**9 + 7


def people_aware_of_secret(n: int, delay: int, forget: int) -> int:
    # Wrong on purpose: lets a person pass the secret on during the day they forget it, so the window runs one day too long.
    learned = [0] * (n + 1)
    learned[1] = 1
    for day in range(2, n + 1):
        sharers = sum(learned[d] for d in range(1, day) if delay <= day - d <= forget)
        learned[day] = sharers % MOD
    return sum(learned[d] for d in range(max(1, n - forget + 1), n + 1)) % MOD
