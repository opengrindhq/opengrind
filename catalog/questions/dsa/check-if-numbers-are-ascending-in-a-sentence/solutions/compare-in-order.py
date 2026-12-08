def are_numbers_ascending(s: str) -> bool:
    previous = -1
    for token in s.split(" "):
        if token.isdigit():
            value = int(token)
            if value <= previous:
                return False
            previous = value
    return True
