def sum_palindromes(n: int) -> str:
    half_length = (n + 1) // 2
    first = 0 if n == 1 else 10 ** (half_length - 1)
    last = 10 ** half_length - 1
    total = 0
    for half in range(first, last + 1):
        left = str(half)
        right = left[::-1][n % 2:]  # an odd length has one middle digit, already in left
        number = int(left + right)
        total += number
    return str(total)
