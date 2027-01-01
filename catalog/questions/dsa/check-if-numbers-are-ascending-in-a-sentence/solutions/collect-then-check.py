def are_numbers_ascending(s: str) -> bool:
    tokens = s.split(" ")
    numbers = []
    for token in tokens:
        if token.isdigit():
            numbers.append(int(token))
    for i in range(1, len(numbers)):
        value = numbers[i]
        before = numbers[i - 1]
        if value <= before:
            return False
    return True
