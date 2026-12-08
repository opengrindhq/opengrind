def count_good_numbers(n: int) -> int:
    mod = 10**9 + 7
    total = 1
    for i in range(n):
        total = total * (5 if i % 2 == 0 else 4) % mod
    return total
