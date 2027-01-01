def reformat_number(number: str) -> str:
    # Wrong on purpose: cuts threes all the way down and keeps whatever is left as the last block.
    blocks = []
    digits = "".join(ch for ch in number if ch.isdigit())
    while len(digits) > 3:
        blocks.append(digits[:3])
        digits = digits[3:]
    blocks.append(digits)
    answer = "-".join(blocks)
    return answer
