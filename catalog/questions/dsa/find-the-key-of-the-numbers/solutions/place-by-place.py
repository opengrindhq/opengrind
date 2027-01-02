def generate_key(num1: int, num2: int, num3: int) -> int:
    key = 0
    # Walk the places from thousands down to ones, so the key is built left to right.
    for place in (1000, 100, 10, 1):
        # Dividing drops every digit after this place, so the digit we want comes last.
        fronts = [num // place for num in (num1, num2, num3)]
        digits = [front % 10 for front in fronts]
        smallest = min(digits)
        key = key * 10 + smallest
    return key
