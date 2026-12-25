def is_long_pressed_name(name: str, typed: str) -> bool:
    # Wrong on purpose: explains every typed letter, but never asks whether the whole name was typed.
    i = 0
    for j, letter in enumerate(typed):
        if i < len(name) and name[i] == letter:
            i += 1
        elif j == 0 or typed[j - 1] != letter:
            return False
    return True
