def count_digit_times(low, high, digit, times):
    def count_up_to(limit):
        s = str(limit)
        memo = {}

        # How many ways the places from pos on can finish a matching number.
        # used: copies of digit so far. begun: a non-zero digit has appeared.
        # tight: the digits so far are still the same as limit's.
        def go(pos, used, begun, tight):
            if used > times:
                return 0
            if pos == len(s):
                return int(begun and used == times)
            key = (pos, used, begun, tight)
            known = key in memo
            if known:
                ways = memo[key]
                return ways
            top = int(s[pos]) if tight else 9
            # A 0 before the number has begun is not one of its digits, so it is never a copy.
            ways = sum(
                go(pos + 1, used + int(d == digit and (begun or d > 0)), begun or d > 0, tight and d == top)
                for d in range(top + 1)
            )
            memo[key] = ways
            return ways

        return go(0, 0, False, True)

    up_to_high = count_up_to(high)
    below_low = count_up_to(low - 1)
    return up_to_high - below_low
