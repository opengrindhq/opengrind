MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    # ways[j]: arrangements of the values placed so far whose last value has rank j among them.
    ways = [1]
    for c in s:
        m = len(ways)
        prefix = [0]
        for w in ways:
            prefix.append((prefix[-1] + w) % MOD)
        if c == "I":
            # The next value is bigger, so the last value must rank below the new one.
            ways = prefix
        else:
            # The next value is smaller, so the last value keeps rank j or higher.
            ways = [(prefix[m] - prefix[j]) % MOD for j in range(m + 1)]
    return sum(ways) % MOD
