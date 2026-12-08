def add_to_array_form(num: list[int], k: int) -> list[int]:
    result = []
    carry = k
    for digit in reversed(num):
        carry += digit
        result.append(carry % 10)
        carry //= 10
    while carry > 0:
        result.append(carry % 10)
        carry //= 10
    return result[::-1]
