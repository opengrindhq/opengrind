def plus_one(digits):
    result = list(digits)
    for i in range(len(result) - 1, -1, -1):
        digit = result[i]
        total = digit + 1
        if digit < 9:
            result[i] = total
            return result
        result[i] = 0  # total is 10: write 0 and add one to the digit on the left
    return [1] + result  # every digit was 9
