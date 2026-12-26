def chalk_replacer(chalk, k):
    # Every full trip uses the same chalk, so only what is left after the full trips matters.
    trip = sum(chalk)
    left = k % trip
    for i, use in enumerate(chalk):
        if left < use:
            return i
        left -= use
    return -1
