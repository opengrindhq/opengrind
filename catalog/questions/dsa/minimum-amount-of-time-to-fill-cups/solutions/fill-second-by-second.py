def fill_cups(amount: list[int]) -> int:
    left = amount[:]
    cups_left = sum(left)
    seconds = 0
    while cups_left > 0:
        # The kind with the most cups left.
        top = 0
        for kind in range(1, 3):
            if left[kind] > left[top]:
                top = kind
        # The kind with the most cups left among the other two.
        other = 1 if top == 0 else 0
        for kind in range(3):
            if kind != top and left[kind] > left[other]:
                other = kind
        left[top] -= 1
        cups_left -= 1
        if left[other] > 0:
            left[other] -= 1
            cups_left -= 1
        seconds += 1
    return seconds
