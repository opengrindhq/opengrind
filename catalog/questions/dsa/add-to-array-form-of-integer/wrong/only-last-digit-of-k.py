def add_to_array_form(num: list[int], k: int) -> list[int]:
    # Wrong on purpose: only the last digit of k is used.
    written = []
    carry = k % 10
    for digit in reversed(num):
        total = carry + digit
        written.append(total % 10)
        carry = total // 10
    while carry > 0:
        total = carry
        written.append(total % 10)
        carry = total // 10
    return written[::-1]
