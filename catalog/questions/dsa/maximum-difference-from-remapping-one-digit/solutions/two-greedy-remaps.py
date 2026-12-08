def min_max_difference(num: int) -> int:
    digits = str(num)
    growing = next((ch for ch in digits if ch != "9"), None)
    largest = int(digits.replace(growing, "9")) if growing is not None else num
    smallest = int(digits.replace(digits[0], "0"))
    return largest - smallest
