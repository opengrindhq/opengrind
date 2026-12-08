import math

def count_lucky_numbers(l: int, r: int) -> int:
    # Wrong on purpose: in the last group, only the square of the root is counted.
    def up_to(n: int) -> int:
        if n <= 0:
            return 0
        s = math.isqrt(n)
        total = 3 * (s - 1)
        if s * s <= n:
            total += 1
        return total
    return up_to(r) - up_to(l - 1)
