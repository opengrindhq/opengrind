def smallest_binary_multiple(n: int) -> str:
    count = 0
    while True:
        count += 1
        number = bin(count)[2:]
        rest = int(number) % n
        if rest == 0:
            return number
