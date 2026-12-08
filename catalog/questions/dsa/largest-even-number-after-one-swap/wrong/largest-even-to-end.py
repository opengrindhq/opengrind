def largest_even_after_swap(s: str) -> str:
    # Wrong on purpose: move the largest even digit to the end, wherever it sits.
    evens = [i for i in range(len(s) - 1) if int(s[i]) % 2 == 0]
    if not evens:
        return "-1"
    i = max(evens, key=lambda k: s[k])
    chars = list(s)
    chars[i], chars[-1] = chars[-1], chars[i]
    return "".join(chars)
