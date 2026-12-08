def chalk_replacer(chalk, k):
    # Wrong on purpose: the class goes round only once, however much chalk is left after that.
    total = sum(chalk)
    if k >= total:
        k -= total
    for i, use in enumerate(chalk):
        if k < use:
            return i
        k -= use
    return -1
