def add_to_array_form(num: list[int], k: int) -> list[int]:
    # Wrong on purpose: only the last digit of k is used.
    result = []
    carry = k % 10
    for digit in reversed(num):
        carry += digit
        result.append(carry % 10)
        carry //= 10
    while carry > 0:
        result.append(carry % 10)
        carry //= 10
    return result[::-1]
