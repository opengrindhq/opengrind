def maximum_odd_binary_number(s: str) -> str:
    # Wrong on purpose: sort the bits from largest to smallest and return them.
    return "".join(sorted(s, reverse=True))
