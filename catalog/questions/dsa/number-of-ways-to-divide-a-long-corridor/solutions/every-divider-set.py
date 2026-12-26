MOD = 10 ** 9 + 7


def number_of_ways(corridor: str) -> int:
    n = len(corridor)
    count = 0
    # Try every set of dividers: bit i-1 of mask means a divider between positions i-1 and i.
    for mask in range(1 << (n - 1)):
        cuts = [0] + [i for i in range(1, n) if mask >> (i - 1) & 1] + [n]
        sections = [corridor[a:b] for a, b in zip(cuts, cuts[1:])]
        seats = [section.count("S") for section in sections]
        if all(held == 2 for held in seats):
            count += 1
    return count % MOD
