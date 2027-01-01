MOD = 10**9 + 7


def count_good_subsequences(s: str) -> int:
    n = len(s)
    total = 0
    # Bit i of mask says whether position i is taken.
    for mask in range(1, 1 << n):
        taken = [i for i in range(n) if mask >> i & 1]
        uses = {}
        for i in taken:
            uses[s[i]] = uses.get(s[i], 0) + 1
        most = max(uses.values())
        least = min(uses.values())
        if most == least:
            total += 1
    return total % MOD
