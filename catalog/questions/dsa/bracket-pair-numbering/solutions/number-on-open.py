def number_brackets(s: str) -> list[int]:
    out = []
    open_numbers = []
    next_number = 1
    for ch in s:
        if ch == '(':
            out.append(next_number)
            open_numbers.append(next_number)
            next_number += 1
        else:
            out.append(open_numbers.pop())
    return out
