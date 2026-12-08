MOD = 1_000_000_007


def num_factored_binary_trees(arr: list[int]) -> int:
    # Wrong on purpose: never builds a value from the same factor twice.
    values = sorted(arr)
    ways = {}
    for x in values:
        total = 1
        for a in values:
            if a >= x:
                break
            b = x // a
            if x % a == 0 and b in ways and a != b:
                total += ways[a] * ways[b]
        ways[x] = total % MOD
    return sum(ways.values()) % MOD
