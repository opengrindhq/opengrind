def integer_replacement(n):
    memo = {1: 0}

    def fewest(m):
        if m in memo:
            return memo[m]
        # move names the choice being tried, so a trace of the calls can be read.
        if m % 2 == 0:
            move = "/2"
            rest = fewest(m // 2)
        else:
            move = "-1"
            down = fewest(m - 1)
            move = "+1"
            up = fewest(m + 1)
            rest = min(down, up)
        best = rest + 1
        memo[m] = best
        return best

    return fewest(n)
