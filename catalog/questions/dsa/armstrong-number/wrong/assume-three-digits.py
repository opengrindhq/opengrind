def is_armstrong(num: int) -> bool:
    # Wrong on purpose: always cubes the digits, as in the common three-digit example.
    total = sum(int(d) ** 3 for d in str(num))
    return total == num
