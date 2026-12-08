def largest_even_after_swap(s: str) -> str:
    last = int(s[-1])
    target = -1
    for i in range(len(s) - 1):
        digit = int(s[i])
        if digit % 2 == 0 and digit < last:
            target = i
            break
    if target == -1:
        for i in range(len(s) - 2, -1, -1):
            if int(s[i]) % 2 == 0:
                target = i
                break
    if target == -1:
        return "-1"
    chars = list(s)
    chars[target], chars[-1] = chars[-1], chars[target]
    return "".join(chars)
