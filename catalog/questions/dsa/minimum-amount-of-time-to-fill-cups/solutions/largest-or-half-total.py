def fill_cups(amount: list[int]) -> int:
    biggest = max(amount)
    total = 0
    for cups in amount:
        total += cups
    half = (total + 1) // 2
    seconds = max(biggest, half)
    return seconds
