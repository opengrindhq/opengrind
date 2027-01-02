def largest_even_after_swap(s: str) -> str:
    # Wrong on purpose: move the largest even digit to the end, wherever it sits.
    largest = -1
    target = -1
    for i in range(len(s) - 1):
        digit = int(s[i])
        if digit % 2 == 0 and digit > largest:
            largest = digit
            target = i
    if target == -1:
        return "-1"
    chars = list(s)
    chars[target], chars[-1] = chars[-1], chars[target]
    return "".join(chars)
