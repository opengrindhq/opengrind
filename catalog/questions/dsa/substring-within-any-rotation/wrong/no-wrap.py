def substring_in_rotation(s: str, t: str) -> bool:
    # Wrong on purpose: reads s only from left to right, never round the end.
    return t in s
