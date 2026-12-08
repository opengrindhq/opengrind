MOD = 10**9 + 7


def string_count(n: int) -> int:
    # Slip: counts strings that have at least one l, one e and one t, forgetting that leet needs two e.
    return (pow(26, n, MOD) - 3 * pow(25, n, MOD) + 3 * pow(24, n, MOD) - pow(23, n, MOD)) % MOD
