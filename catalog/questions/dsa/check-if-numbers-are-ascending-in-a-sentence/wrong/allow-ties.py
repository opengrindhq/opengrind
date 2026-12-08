def are_numbers_ascending(s: str) -> bool:
    # Wrong on purpose: a number equal to the one before it is let through.
    previous = -1
    for token in s.split(" "):
        if token.isdigit():
            value = int(token)
            if value < previous:
                return False
            previous = value
    return True
