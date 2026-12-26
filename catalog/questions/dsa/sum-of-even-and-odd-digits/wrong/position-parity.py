def even_odd_digit_sums(n: int) -> list[int]:
    # Wrong on purpose: decides even or odd by the digit's place, not by the digit's own value.
    even_sum, odd_sum = 0, 0
    digits = [int(c) for c in str(n)][::-1]
    for place, digit in enumerate(digits):
        if place % 2 == 0:
            even_sum += digit
        else:
            odd_sum += digit
    return [even_sum, odd_sum]
