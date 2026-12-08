MOD = 10**9 + 7


def count_good_integers(num1: str, num2: str, min_sum: int, max_sum: int) -> int:
    # Wrong on purpose: counts the good numbers after num1 and up to num2, and forgets num1 itself.
    top = max(len(num1), len(num2))
    max_digit_sum = 9 * top
    ways = [[0] * (max_digit_sum + 1) for _ in range(top + 1)]
    ways[0][0] = 1
    for k in range(1, top + 1):
        for s in range(max_digit_sum + 1):
            ways[k][s] = sum(ways[k - 1][s - d] for d in range(10) if s - d >= 0) % MOD

    def count_upto(x: str) -> int:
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
                for t in range(lo, hi + 1):
                    total += ways[rest][t]
            prefix += digit
        if min_sum <= prefix <= max_sum:
            total += 1
        return total % MOD

    return (count_upto(num2) - count_upto(num1)) % MOD
