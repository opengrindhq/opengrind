MOD = 1_000_000_007


def num_factored_binary_trees(arr: list[int]) -> int:
    values = sorted(arr)
    ways = {}
    for x in values:
        total = 1  # the tree that is just x
        for a in values:
            if a >= x:
                break
            b = x // a
            rest = x % a
            # a goes on the left and b on the right; the swapped pair is found when the loop reaches b.
            if rest == 0 and b in ways:
                left_ways, right_ways = ways[a], ways[b]
                total += left_ways * right_ways
        ways[x] = total % MOD
    return sum(ways.values()) % MOD
