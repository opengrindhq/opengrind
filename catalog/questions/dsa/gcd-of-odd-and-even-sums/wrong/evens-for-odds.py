def odd_even_gcd(n: int) -> int:
    # Wrong on purpose: the odd sum is built from 0, 2, 4, ... instead of 1, 3, 5, ...
    sum_odd = 0
    for i in range(n):
        sum_odd += 2 * i
    sum_even = n * (n + 1)
    a, b = sum_odd, sum_even
    while b:
        a, b = b, a % b
    return a
