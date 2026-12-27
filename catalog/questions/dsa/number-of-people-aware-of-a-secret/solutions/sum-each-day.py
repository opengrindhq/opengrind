MOD = 10**9 + 7


def people_aware_of_secret(n: int, delay: int, forget: int) -> int:
    # learned[day]: people who first hear the secret that day. Day 1 has one; index 0 is unused.
    learned = [0, 1] + [0] * (n - 1)
    for day in range(2, n + 1):
        # The groups telling today heard it on the days from first to last.
        first = max(1, day - forget + 1)
        last = day - delay
        tellers = 0
        for heard in range(first, last + 1):
            tellers += learned[heard]
        learned[day] = tellers % MOD
    # Still holding it once day n has ended: the groups that heard it on the last `forget` days.
    first = max(1, n - forget + 1)
    known = sum(learned[first:]) % MOD
    return known
