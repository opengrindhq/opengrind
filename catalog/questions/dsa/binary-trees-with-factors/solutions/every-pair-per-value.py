MOD = 1_000_000_007


def num_factored_binary_trees(arr: list[int]) -> int:
    values = sorted(arr)
    ways = {}
    for x in values:
        total = 1  # the tree that is just x
        for a in values:
            for b in values:
                if a * b == x and a in ways and b in ways:
                    total += ways[a] * ways[b]
        ways[x] = total % MOD
    return sum(ways.values()) % MOD
