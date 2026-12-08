def plus_one(digits):
    # Wrong on purpose: carries one place only.
    result = list(digits)
    result[-1] += 1
    if result[-1] == 10:
        result[-1] = 0
        if len(result) > 1:
            result[-2] += 1
        else:
            result.insert(0, 1)
    return result
