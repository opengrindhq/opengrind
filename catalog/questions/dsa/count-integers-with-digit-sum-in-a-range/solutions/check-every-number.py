MOD = 10**9 + 7


def count_good_integers(num1: str, num2: str, min_sum: int, max_sum: int) -> int:
    count = 0
    for number in range(int(num1), int(num2) + 1):
        digit_sum = 0
        rest = number
        while rest > 0:
            digit_sum += rest % 10
            rest //= 10
        if min_sum <= digit_sum <= max_sum:
            count += 1
    return count % MOD
