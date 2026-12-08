def maximum_number(num: str, change: list[int]) -> str:
    # Wrong on purpose: maps every digit the table makes larger, wherever it sits, as if the run could have gaps.
    return "".join(str(max(int(ch), change[int(ch)])) for ch in num)
