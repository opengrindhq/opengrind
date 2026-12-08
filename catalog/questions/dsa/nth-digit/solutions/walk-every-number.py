def find_nth_digit(n: int) -> int:
    # Write the numbers out one after another, counting digits until the position is reached.
    position = 0
    number = 0
    while True:
        number += 1
        text = str(number)
        if position + len(text) >= n:
            return int(text[n - position - 1])
        position += len(text)
