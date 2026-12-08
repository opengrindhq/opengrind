def is_long_pressed_name(name: str, typed: str) -> bool:
    # Wrong on purpose: only checks that the name's letters appear in order inside the typed text.
    i = 0
    for letter in typed:
        if i < len(name) and name[i] == letter:
            i += 1
    return i == len(name)
