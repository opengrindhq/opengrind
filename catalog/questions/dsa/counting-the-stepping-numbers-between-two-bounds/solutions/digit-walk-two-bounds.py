MOD = 10**9 + 7


def count_stepping_numbers(low: str, high: str) -> int:
    # The range includes both ends, so low is added back when it is stepping itself.
    up_to_high = count_up_to(high)
    up_to_low = count_up_to(low)
    add_back = 1 if is_stepping(low) else 0
    answer = (up_to_high - up_to_low + add_back) % MOD
    return answer


def is_stepping(text: str) -> bool:
    return all(abs(int(a) - int(b)) == 1 for a, b in zip(text, text[1:]))


def count_up_to(bound: str) -> int:
    # Stepping numbers from 1 up to bound, both included.
    digits = [int(c) for c in bound]
    n = len(digits)
    memo = {}

    def walk(pos: int, last: int, tight: bool, started: bool) -> int:
        # last is the digit placed before pos (-1 if none yet). tight means the digits so far equal the bound.
        if pos == n:
            return 1 if started else 0
        key = (pos, last, tight, started)
        if key in memo:
            reused = memo[key]
            return reused
        top = digits[pos] if tight else 9
        # Before the number starts, any digit may come, and a 0 keeps it waiting. After that, only a neighbour of last.
        choices = [d for d in range(top + 1) if not started or abs(d - last) == 1]
        total = sum(
            walk(pos + 1, d if started or d > 0 else -1, tight and d == top, started or d > 0) for d in choices
        ) % MOD
        memo[key] = total
        return total

    return walk(0, -1, True, False)
