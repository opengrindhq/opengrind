def does_alice_win(s: str) -> bool:
    for letter in s:
        if letter in "aeiou":
            return True
    return False
