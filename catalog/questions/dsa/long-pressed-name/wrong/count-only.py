def is_long_pressed_name(name: str, typed: str) -> bool:
    # Wrong on purpose: compares how often each letter appears, and ignores the order of the letters.
    if set(name) != set(typed):
        return False
    return all(typed.count(c) >= name.count(c) for c in set(name))
