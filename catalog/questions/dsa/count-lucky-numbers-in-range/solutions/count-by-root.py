import math

def count_lucky_numbers(l: int, r: int) -> int:
    def up_to(n: int) -> int:
        if n <= 0:
            return 0
        root = math.isqrt(n)
        full = 3 * (root - 1)  # every smaller root has all three of its lucky numbers
        total = full
        for k in range(3):
            x = root * root + k * root
            counted = 1 if x <= n else 0
            total += counted
        return total

    high = up_to(r)
    low = up_to(l - 1)
    answer = high - low
    return answer
