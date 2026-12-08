def chalk_replacer(chalk, k):
    # Wrong on purpose: a student who has exactly enough chalk is taken to need a replacement.
    left = k % sum(chalk)
    for i, use in enumerate(chalk):
        if left <= use:
            return i
        left -= use
    return -1
