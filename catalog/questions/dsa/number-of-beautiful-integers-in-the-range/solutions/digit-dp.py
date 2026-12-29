def number_of_beautiful_integers(low: int, high: int, k: int) -> int:
    def count_up_to(limit: int) -> int:
        if limit <= 0:
            return 0
        digits = [int(ch) for ch in str(limit)]
        memo = {}

        # How many ways the places from pos on can finish a beautiful number.
        # rem: what the start leaves when divided by k. gap: its even digits minus its odd ones.
        # begun: a non-zero digit has appeared. tight: the start still matches limit.
        def go(pos: int, rem: int, gap: int, begun: bool, tight: bool) -> int:
            if pos == len(digits):
                return int(begun and rem == 0 and gap == 0)
            key = (pos, rem, gap, begun)
            seen = not tight and key in memo
            if seen:
                ways = memo[key]
                return ways
            top = digits[pos] if tight else 9
            # A 0 before the number has begun is not one of its digits: rem and gap stay 0.
            ways = (0 if begun else go(pos + 1, 0, 0, False, False)) + sum(
                go(pos + 1, (rem * 10 + d) % k, gap + (1 if d % 2 == 0 else -1), True, tight and d == top)
                for d in range(0 if begun else 1, top + 1)
            )
            if not tight:
                memo[key] = ways
            return ways

        return go(0, 0, 0, False, True)

    up_to_high = count_up_to(high)
    below_low = count_up_to(low - 1)
    return up_to_high - below_low
