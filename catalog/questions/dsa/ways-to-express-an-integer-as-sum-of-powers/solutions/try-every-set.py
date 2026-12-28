MOD = 10**9 + 7


def number_of_ways(n, x):
    def count(remaining, base):
        power = base ** x
        if remaining == 0:
            return 1
        if power > remaining:
            return 0
        ways = 0
        # Take this number's power, or take 0: leave the number out. Nothing is remembered between branches.
        for taken in (power, 0):
            ways += count(remaining - taken, base + 1)
        return ways

    total = count(n, 1)
    return total % MOD
