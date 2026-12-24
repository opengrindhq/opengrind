def maximum_swap(num: int) -> int:
    digits = list(str(num))
    last = [-1] * 10  # last[d] is the last position of digit d, or -1
    for i in range(len(digits)):
        d = int(digits[i])
        last[d] = i  # a later copy replaces an earlier one
    for i in range(len(digits)):
        d = int(digits[i])
        # Try the biggest digit first. Its last copy is the one that moves.
        for bigger in range(9, d, -1):
            j = last[bigger]
            if j > i:
                digits[i], digits[j] = digits[j], digits[i]
                return int("".join(digits))
    return num
