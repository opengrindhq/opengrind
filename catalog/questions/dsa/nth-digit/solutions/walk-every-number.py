def find_nth_digit(n: int) -> int:
    position = 0  # digits written so far
    number = 0
    while True:
        number += 1
        text = str(number)
        end = position + len(text)  # the position of this number's last digit
        if end >= n:
            return int(text[n - position - 1])
        position = end
