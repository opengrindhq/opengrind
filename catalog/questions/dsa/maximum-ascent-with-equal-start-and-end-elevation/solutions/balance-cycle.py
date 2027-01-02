def max_ascent(days: int, up: int, down: int) -> int:
    a, b = up, down
    while b > 0:
        a, b = b, a % b
    g = a  # the greatest common divisor
    ups = down // g  # ascending days in one block
    downs = up // g  # descending days in one block
    block_days = ups + downs
    block_gain = ups * up
    blocks = days // block_days
    total = blocks * block_gain
    return total
