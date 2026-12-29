def query_string(s: str, n: int) -> bool:
    for value in range(1, n + 1):
        piece = format(value, "b")  # the spelling, with no leading zeros
        at = s.find(piece)
        if at < 0:
            return False
    return True
