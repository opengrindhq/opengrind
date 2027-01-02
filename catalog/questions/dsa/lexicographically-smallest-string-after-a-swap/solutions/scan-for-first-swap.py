def get_smallest_string(s):
    digits = list(s)
    for i in range(len(digits) - 1):
        left, right = digits[i], digits[i + 1]
        same_parity = (int(left) - int(right)) % 2 == 0
        if left > right and same_parity:
            digits[i], digits[i + 1] = right, left
            break
    return "".join(digits)
