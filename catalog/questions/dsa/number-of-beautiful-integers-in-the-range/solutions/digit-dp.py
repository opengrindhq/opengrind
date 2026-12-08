from functools import lru_cache


def number_of_beautiful_integers(low: int, high: int, k: int) -> int:
    def count_up_to(limit: int) -> int:
        if limit <= 0:
            return 0
        digits = [int(ch) for ch in str(limit)]

        @lru_cache(maxsize=None)
        def go(pos: int, rem: int, balance: int, started: bool, tight: bool) -> int:
            if pos == len(digits):
                return 1 if started and balance == 0 and rem == 0 else 0
            top = digits[pos] if tight else 9
            total = 0
            for d in range(top + 1):
                still_tight = tight and d == top
                if not started and d == 0:
                    total += go(pos + 1, 0, 0, False, still_tight)
                else:
                    step = 1 if d % 2 == 0 else -1
                    total += go(pos + 1, (rem * 10 + d) % k, balance + step, True, still_tight)
            return total

        return go(0, 0, 0, False, True)

    return count_up_to(high) - count_up_to(low - 1)
