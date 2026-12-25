def count_good_numbers(n: int) -> int:
    mod = 10**9 + 7
    total = 1
    for i in range(n):
        choices = 5 if i % 2 == 0 else 4
        total = total * choices % mod
    return total
