def last_remaining(n):
    head, step, remaining, from_left = 1, 1, n, True
    while remaining > 1:
        if from_left or remaining % 2 == 0:
            head += step
        remaining //= 2
        step *= 2
        from_left = not from_left
    return head
