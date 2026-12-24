def add_to_array_form(num: list[int], k: int) -> list[int]:
    written = []  # digits of the answer, ones first
    carry = k
    for digit in reversed(num):
        total = carry + digit
        written.append(total % 10)
        carry = total // 10
    while carry > 0:
        total = carry  # num has no digit here
        written.append(total % 10)
        carry = total // 10
    return written[::-1]
