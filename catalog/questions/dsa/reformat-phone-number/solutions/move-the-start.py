def reformat_number(number: str) -> str:
    digits = "".join(ch for ch in number if ch.isdigit())
    blocks = []
    start = 0
    while start < len(digits):
        left = len(digits) - start  # digits not yet in a block
        size = min(3, left)
        if left == 4:
            size = 2  # a block of three would leave one digit alone
        block = digits[start:start + size]
        blocks.append(block)
        start += size
    return "-".join(blocks)
