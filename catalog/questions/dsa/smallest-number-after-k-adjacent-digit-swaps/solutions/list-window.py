def min_integer(num: str, k: int) -> str:
    digits = list(num)
    n = len(digits)
    for i in range(n):
        # Any digit within k places ahead of position i can be brought to i.
        end = min(n, i + k + 1)
        j = min(range(i, end), key=lambda j: (digits[j], j))
        digits.insert(i, digits.pop(j))
        k -= j - i
        if k == 0:
            break
    return "".join(digits)
