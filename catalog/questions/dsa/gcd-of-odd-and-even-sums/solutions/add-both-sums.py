def odd_even_gcd(n: int) -> int:
    odd_sum = 0
    even_sum = 0
    for i in range(1, n + 1):
        odd = 2 * i - 1
        even = 2 * i
        odd_sum += odd
        even_sum += even

    a = odd_sum
    b = even_sum
    while b:
        a, b = b, a % b
    return a
