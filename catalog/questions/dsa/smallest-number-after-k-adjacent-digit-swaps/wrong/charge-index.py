def min_integer(num: str, k: int) -> str:
    digits = list(num)
    n = len(digits)
    for i in range(n):
        end = min(n, i + k + 1)
        j = min(range(i, end), key=lambda j: (digits[j], j))
        digits.insert(i, digits.pop(j))
        # Wrong on purpose: charges the digit's index in the whole string, not how far it travelled from the front.
        k -= j
        if k <= 0:
            break
    return "".join(digits)
