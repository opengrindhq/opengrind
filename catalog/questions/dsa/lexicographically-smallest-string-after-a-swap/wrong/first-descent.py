def get_smallest_string(s):
    # Wrong on purpose: swaps the first out-of-order pair and forgets the parity rule.
    digits = list(s)
    for i in range(len(digits) - 1):
        if digits[i] > digits[i + 1]:
            digits[i], digits[i + 1] = digits[i + 1], digits[i]
            break
    return "".join(digits)
