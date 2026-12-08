def number_brackets(s: str) -> list[int]:
    # Wrong on purpose: numbers pairs in the order they close.
    out = [0] * len(s)
    open_at = []
    counter = 0
    for i, ch in enumerate(s):
        if ch == '(':
            open_at.append(i)
        else:
            j = open_at.pop()
            counter += 1
            out[j] = counter
            out[i] = counter
    return out
