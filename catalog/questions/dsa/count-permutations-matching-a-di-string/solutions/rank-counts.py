MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    # ways[j]: arrangements of the numbers placed so far whose last number has rank j among them.
    ways = [1]
    for letter in s:
        m = len(ways)
        # prefix[j]: the sum of the first j counts, so the ranks below j.
        prefix = [0]
        for w in ways:
            prefix.append((prefix[-1] + w) % MOD)
        whole = prefix[m]
        if letter == "I":
            # A rise: the last number ranked below j.
            ways = prefix
        else:
            # A fall: the last number ranked j or higher.
            ways = [(whole - prefix[j]) % MOD for j in range(m + 1)]
    return sum(ways) % MOD
