def number_brackets(s: str) -> list[int]:
    out = []
    paired = [False] * len(s)
    next_number = 1
    for i, ch in enumerate(s):
        if ch == '(':
            out.append(next_number)
            next_number += 1
        else:
            j = i - 1
            while paired[j]:
                j -= 1
            out.append(out[j])
            paired[i] = True
            paired[j] = True
    return out
