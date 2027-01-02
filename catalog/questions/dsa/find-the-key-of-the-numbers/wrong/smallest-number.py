def generate_key(num1: int, num2: int, num3: int) -> int:
    # Wrong on purpose: one number rarely has the lowest digit in every column.
    return min(num1, num2, num3)
