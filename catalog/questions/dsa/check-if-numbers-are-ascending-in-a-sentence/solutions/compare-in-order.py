def are_numbers_ascending(s: str) -> bool:
    tokens = s.split(" ")
    previous = -1  # smaller than every number, so the first one always passes
    for token in tokens:
        is_number = token.isdigit()
        if is_number:
            value = int(token)
            if value <= previous:
                return False
            previous = value
    return True
