def chalk_replacer(chalk, k):
    # Full trips use the same chalk each time, so only what is left after them matters.
    left = k % sum(chalk)
    for i, use in enumerate(chalk):
        if left < use:
            return i
        left -= use
    return -1
