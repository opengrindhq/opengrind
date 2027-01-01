def reformat_number(number: str) -> str:
    blocks = []
    digits = "".join(ch for ch in number if ch.isdigit())
    while len(digits) > 4:
        block = digits[:3]
        blocks.append(block)
        digits = digits[3:]  # everything after the block is copied into a new string
    if len(digits) == 4:
        # Two pairs, so no block is left with a single digit.
        blocks += [digits[:2], digits[2:]]
    else:
        blocks.append(digits)
    answer = "-".join(blocks)
    return answer
