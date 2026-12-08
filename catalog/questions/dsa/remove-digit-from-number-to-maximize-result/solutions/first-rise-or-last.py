def remove_digit(number: str, digit: str) -> str:
    last = -1
    for i, ch in enumerate(number):
        if ch != digit:
            continue
        last = i
        # The first chosen digit with a bigger digit after it wins: the bigger digit moves into its place.
        if i + 1 < len(number) and number[i + 1] > digit:
            return number[:i] + number[i + 1:]
    return number[:last] + number[last + 1:]
