def generate_key(num1: int, num2: int, num3: int) -> int:
    # Wrong on purpose: pads each number on the right, so the digits no longer line up by place.
    numbers = [str(num).ljust(4, "0") for num in (num1, num2, num3)]
    key = "".join(min(number[place] for number in numbers) for place in range(4))
    return int(key)
