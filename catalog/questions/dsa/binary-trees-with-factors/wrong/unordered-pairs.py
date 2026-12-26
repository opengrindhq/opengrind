MOD = 1_000_000_007


def num_factored_binary_trees(arr: list[int]) -> int:
    # Wrong on purpose: counts each pair of children once, so the left and right order is never told apart.
    values = sorted(arr)
    ways = {}
    for x in values:
        total = 1
        for a in values:
            if a >= x:
                break
            b = x // a
            rest = x % a
            if rest == 0 and b in ways and a <= b:
                left_ways, right_ways = ways[a], ways[b]
                total += left_ways * right_ways
        ways[x] = total % MOD
    return sum(ways.values()) % MOD
