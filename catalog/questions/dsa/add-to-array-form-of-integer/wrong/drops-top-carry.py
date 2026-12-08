def add_to_array_form(num: list[int], k: int) -> list[int]:
    # Wrong on purpose: a carry out of the first digit is lost.
    result = []
    carry = k
    for digit in reversed(num):
        carry += digit
        result.append(carry % 10)
        carry //= 10
    return result[::-1]
