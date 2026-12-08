def are_numbers_ascending(s: str) -> bool:
    # Wrong on purpose: compares the number strings as text.
    previous = ""
    for token in s.split(" "):
        if token.isdigit():
            if token <= previous:
                return False
            previous = token
    return True
