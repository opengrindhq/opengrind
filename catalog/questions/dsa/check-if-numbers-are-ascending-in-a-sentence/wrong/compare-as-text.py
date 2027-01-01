def are_numbers_ascending(s: str) -> bool:
    # Wrong on purpose: compares the number strings as text.
    tokens = s.split(" ")
    previous = ""
    for token in tokens:
        is_number = token.isdigit()
        if is_number:
            if token <= previous:
                return False
            previous = token
    return True
