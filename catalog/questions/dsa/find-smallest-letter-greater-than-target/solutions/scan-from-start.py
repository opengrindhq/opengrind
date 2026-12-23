def next_greatest_letter(letters: list[str], target: str) -> str:
    for i, letter in enumerate(letters):
        if letter > target:
            return letter
    return letters[0]
