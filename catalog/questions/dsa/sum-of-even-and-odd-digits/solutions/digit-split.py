def even_odd_digit_sums(n: int) -> list[int]:
    even_sum, odd_sum = 0, 0
    while True:
        digit = n % 10
        if digit % 2 == 0:
            even_sum += digit
        else:
            odd_sum += digit
        n //= 10
        if n == 0:
            break
    return [even_sum, odd_sum]
