def maximum_number(num: str, change: list[int]) -> str:
    # Wrong on purpose: maps every digit that grows, wherever it sits, as if the run could have gaps.
    digits = list(num)
    for i in range(len(digits)):
        d = int(digits[i])
        mapped = change[d]
        if mapped > d:
            digits[i] = str(mapped)
    return "".join(digits)
