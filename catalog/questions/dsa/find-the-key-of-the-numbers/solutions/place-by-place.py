def generate_key(num1: int, num2: int, num3: int) -> int:
    numbers = [str(num).zfill(4) for num in (num1, num2, num3)]
    key = "".join(min(number[place] for number in numbers) for place in range(4))
    return int(key)
