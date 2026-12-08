def maximum_swap(num: int) -> int:
    digits = list(str(num))
    last = {d: i for i, d in enumerate(digits)}
    for i, d in enumerate(digits):
        # Try the biggest digit first. Its last copy is the one that moves.
        for bigger in range(9, int(d), -1):
            j = last.get(str(bigger))
            if j is not None and j > i:
                digits[i], digits[j] = digits[j], digits[i]
                return int("".join(digits))
    return num
