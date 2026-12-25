MOD = 1_000_000_007


def num_factored_binary_trees(arr: list[int]) -> int:
    # Wrong on purpose: never uses the same value for both children.
    values = sorted(arr)
    ways = {}
    for x in values:
        total = 1
        for a in values:
            if a >= x:
                break
            b = x // a
            rest = x % a
            if rest == 0 and b in ways and a != b:
                left_ways, right_ways = ways[a], ways[b]
                total += left_ways * right_ways
        ways[x] = total % MOD
    return sum(ways.values()) % MOD
