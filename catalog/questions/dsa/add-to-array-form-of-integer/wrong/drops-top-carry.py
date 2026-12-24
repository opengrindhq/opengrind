def add_to_array_form(num: list[int], k: int) -> list[int]:
    # Wrong on purpose: a carry out of the first digit is lost.
    written = []
    carry = k
    for digit in reversed(num):
        total = carry + digit
        written.append(total % 10)
        carry = total // 10
    return written[::-1]
