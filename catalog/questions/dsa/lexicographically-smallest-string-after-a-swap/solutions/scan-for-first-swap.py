def get_smallest_string(s):
    digits = list(s)
    for i in range(len(digits) - 1):
        left, right = digits[i], digits[i + 1]
        if left > right and (int(left) - int(right)) % 2 == 0:
            digits[i], digits[i + 1] = right, left
            break
    return "".join(digits)
