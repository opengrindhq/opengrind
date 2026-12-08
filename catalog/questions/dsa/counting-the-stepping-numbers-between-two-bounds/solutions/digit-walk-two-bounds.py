from functools import lru_cache

MOD = 10**9 + 7


def count_stepping_numbers(low: str, high: str) -> int:
    # The range includes both ends, so low is added back when it is stepping itself.
    return (count_up_to(high) - count_up_to(low) + (1 if is_stepping(low) else 0)) % MOD


def is_stepping(text: str) -> bool:
    return all(abs(int(a) - int(b)) == 1 for a, b in zip(text, text[1:]))


def count_up_to(bound: str) -> int:
    # Stepping numbers from 1 up to bound, both included.
    digits = [int(c) for c in bound]
    n = len(digits)

    @lru_cache(maxsize=None)
    def walk(pos: int, last: int, tight: bool, started: bool) -> int:
        # last is the digit placed before pos (-1 if none yet). tight means the digits so far equal the bound.
        if pos == n:
            return 1 if started else 0
        top = digits[pos] if tight else 9
        total = 0
        for d in range(top + 1):
            still_tight = tight and d == top
            if not started:
                if d == 0:
                    total += walk(pos + 1, -1, still_tight, False)
                else:
                    total += walk(pos + 1, d, still_tight, True)
            elif abs(d - last) == 1:
                total += walk(pos + 1, d, still_tight, True)
        return total % MOD

    return walk(0, -1, True, False)
