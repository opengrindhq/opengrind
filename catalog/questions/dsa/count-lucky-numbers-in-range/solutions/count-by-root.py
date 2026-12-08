import math

def count_lucky_numbers(l: int, r: int) -> int:
    def up_to(n: int) -> int:
        if n <= 0:
            return 0
        s = math.isqrt(n)
        total = 3 * (s - 1)
        for x in (s * s, s * s + s, s * s + 2 * s):
            if x <= n:
                total += 1
        return total
    return up_to(r) - up_to(l - 1)
