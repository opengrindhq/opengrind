MOD = 10**9 + 7


def people_aware_of_secret(n: int, delay: int, forget: int) -> int:
    # learned[day]: people who first hear the secret that day. Day 1 has one; index 0 is unused.
    learned = [0, 1] + [0] * (n - 1)
    # prefix[day]: people who have heard it on any day up to this one, modulo MOD.
    prefix = [0, 1] + [0] * (n - 1)
    for day in range(2, n + 1):
        if day - delay >= 1:
            # Those who heard it at least `delay` days ago, less those who have forgotten it by today.
            ready = prefix[day - delay]
            forgotten = prefix[max(0, day - forget)]
            learned[day] = (ready - forgotten) % MOD
        prefix[day] = (prefix[day - 1] + learned[day]) % MOD
    # Still holding it once day n has ended: everyone who ever heard it, less those who have forgotten.
    forgotten = prefix[max(0, n - forget)]
    known = (prefix[n] - forgotten) % MOD
    return known
