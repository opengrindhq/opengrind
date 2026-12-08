def even_odd_digit_sums(n: int) -> list[int]:
    # Wrong on purpose: decides parity by digit position instead of by the digit's value.
    digits = [int(c) for c in str(n)][::-1]
    even_sum = sum(d for i, d in enumerate(digits) if i % 2 == 0)
    odd_sum = sum(d for i, d in enumerate(digits) if i % 2 == 1)
    return [even_sum, odd_sum]
