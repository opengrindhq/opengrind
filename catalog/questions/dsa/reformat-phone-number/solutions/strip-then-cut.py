def reformat_number(number: str) -> str:
    digits = "".join(ch for ch in number if ch.isdigit())
    blocks = []
    while len(digits) > 4:
        blocks.append(digits[:3])
        digits = digits[3:]
    if len(digits) == 4:
        # Two pairs, so no block is left with a single digit.
        blocks += [digits[:2], digits[2:]]
    else:
        blocks.append(digits)
    return "-".join(blocks)
