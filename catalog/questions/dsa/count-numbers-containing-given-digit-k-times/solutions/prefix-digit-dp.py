def count_digit_times(low, high, digit, times):
    def count_upto(n):
        s = str(n)
        memo = {}

        def go(pos, seen, tight, started):
            if seen > times:
                return 0
            if pos == len(s):
                return 1 if started and seen == times else 0
            key = (pos, seen, tight, started)
            if key in memo:
                return memo[key]
            limit = int(s[pos]) if tight else 9
            total = 0
            for d in range(limit + 1):
                next_tight = tight and d == limit
                if not started and d == 0:
                    total += go(pos + 1, seen, next_tight, False)
                else:
                    total += go(pos + 1, seen + int(d == digit), next_tight, True)
            memo[key] = total
            return total

        return go(0, 0, True, False)

    return count_upto(high) - count_upto(low - 1)
