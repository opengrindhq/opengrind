def even_odd_digit_sums(n: int) -> list[int]:
    # Wrong on purpose: stops while one digit could still be split off, then treats what remains as one digit.
    even_sum, odd_sum = 0, 0
    while n > 10:
        digit = n % 10
        if digit % 2 == 0:
            even_sum += digit
        else:
            odd_sum += digit
        n //= 10
    if n % 2 == 0:
        even_sum += n
    else:
        odd_sum += n
    return [even_sum, odd_sum]
