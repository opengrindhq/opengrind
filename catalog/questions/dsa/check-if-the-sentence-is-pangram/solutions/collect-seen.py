def check_if_pangram(sentence: str) -> bool:
    seen = set()
    for letter in sentence:
        seen.add(letter)
        if len(seen) == 26:
            return True
    return False
