def last_remaining(n):
    head, step, remaining, from_left = 1, 1, n, True
    while remaining > 1:
        # A pass from the left always removes the first survivor; from the right, only when the count is odd.
        if from_left or remaining % 2 == 1:
            head += step
        remaining //= 2
        step *= 2
        from_left = not from_left
    return head
