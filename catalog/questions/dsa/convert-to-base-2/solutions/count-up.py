def base_neg2(n: int) -> str:
    tried = 0
    while True:
        text = bin(tried)[2:]
        value = 0
        place = 1
        for digit in reversed(text):
            if digit == "1":
                value += place
            place *= -2
        if value == n:
            return text
        tried += 1
