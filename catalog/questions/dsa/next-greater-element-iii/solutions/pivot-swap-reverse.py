def step_up(digits: list[int]) -> bool:
    # Turns the digits into their next larger arrangement. False when there is none.
    last = len(digits) - 1
    tail = last  # everything from tail on never rises: its largest order
    i = tail - 1
    while i >= 0 and digits[i] >= digits[tail]:
        tail = i
        i -= 1
    if i < 0:
        return False
    # The tail never rises, so the first larger digit from the right is the smallest larger one.
    j = last
    while digits[j] <= digits[i]:
        j -= 1
    digits[i], digits[j] = digits[j], digits[i]
    digits[tail:] = digits[tail:][::-1]
    return True


def next_greater_element(n: int) -> int:
    limit = 2**31 - 1
    text = str(n)
    number = []
    for letter in text:
        number.append(int(letter))
    if not step_up(number):
        return -1
    result = int("".join(map(str, number)))
    return result if result <= limit else -1
