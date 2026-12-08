def plus_one(digits):
    # Wrong on purpose: when every digit is nine, returns the zeros and forgets the leading one.
    result = list(digits)
    for i in range(len(result) - 1, -1, -1):
        if result[i] < 9:
            result[i] += 1
            return result
        result[i] = 0
    return result
