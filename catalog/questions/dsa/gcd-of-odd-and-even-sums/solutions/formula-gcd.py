def odd_even_gcd(n: int) -> int:
    # The first n odd numbers add up to n squared; the first n even numbers add up to n times n plus one.
    a = n * n
    b = n * (n + 1)
    while b:
        a, b = b, a % b
    return a
