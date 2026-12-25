def is_long_pressed_name(name: str, typed: str) -> bool:
    i = 0
    for j, letter in enumerate(typed):
        repeats = j > 0 and typed[j - 1] == letter
        if i < len(name) and name[i] == letter:
            i += 1
        elif not repeats:
            return False
    return i == len(name)
