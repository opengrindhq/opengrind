def number_of_ways(n, x):
    def count(remaining, base):
        # Either this base is in the set, or it is not. Nothing is remembered between branches.
        if remaining == 0:
            return 1
        power = base ** x
        if power > remaining:
            return 0
        return count(remaining - power, base + 1) + count(remaining, base + 1)

    return count(n, 1) % (10**9 + 7)
