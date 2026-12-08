from math import gcd


def count_roll_sequences(n: int) -> int:
    # Wrong on purpose: checks each roll only against the roll just before it, so a value
    # can come back two rolls later.
    MOD = 10**9 + 7
    ways = [0] + [1] * 6  # ways[v]: sequences ending in roll v
    for _ in range(n - 1):
        nxt = [0] * 7
        for v in range(1, 7):
            for w in range(1, 7):
                if w != v and gcd(v, w) == 1:
                    nxt[w] = (nxt[w] + ways[v]) % MOD
        ways = nxt
    return sum(ways) % MOD
