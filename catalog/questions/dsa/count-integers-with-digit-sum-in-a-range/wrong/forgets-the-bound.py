MOD = 10**9 + 7


def count_good_integers(num1: str, num2: str, min_sum: int, max_sum: int) -> int:
    top = max(len(num1), len(num2))
    max_digit_sum = 9 * top
    ways = [[0] * (max_digit_sum + 1) for _ in range(top + 1)]
    ways[0][0] = 1
    for k in range(1, top + 1):
        for s in range(max_digit_sum + 1):
            ways[k][s] = sum(ways[k - 1][s - d] for d in range(10) if s - d >= 0) % MOD

    def count_upto(x: str) -> int:
        # Wrong on purpose: counts only the numbers below x, and never tests x itself.
        total = 0
        prefix = 0
        length = len(x)
        for i, ch in enumerate(x):
            digit = int(ch)
            rest = length - i - 1
            for d in range(digit):
                base = prefix + d
                lo = max(0, min_sum - base)
                hi = min(max_sum - base, max_digit_sum)
                found = sum(ways[rest][t] for t in range(lo, hi + 1))
                total += found
            prefix += digit
        return total % MOD

    up_to_high = count_upto(num2)
    up_to_low = count_upto(num1)
    low_itself = 1 if min_sum <= sum(int(c) for c in num1) <= max_sum else 0
    return (up_to_high - up_to_low + low_itself) % MOD
