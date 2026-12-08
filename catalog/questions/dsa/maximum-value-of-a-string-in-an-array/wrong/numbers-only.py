def maximum_value(strs: list[str]) -> int:
    # Wrong on purpose: only the digit strings are counted, so a word with a letter never contributes its length.
    numbers = [int(s) for s in strs if s.isdigit()]
    return max(numbers, default=0)
