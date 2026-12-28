def min_integer(num: str, k: int) -> str:
    digits = list(num)
    n = len(digits)
    for i in range(n):
        # Any digit within k places ahead of position i can be brought to i.
        end = min(n, i + k + 1)
        j = i
        for t in range(i + 1, end):
            if digits[t] < digits[j]:
                j = t
        smallest = digits[j]
        cost = j - i
        digits.pop(j)
        digits.insert(i, smallest)
        k -= cost
        if k == 0:
            break
    return "".join(digits)
