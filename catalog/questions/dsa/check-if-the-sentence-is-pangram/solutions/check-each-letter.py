def check_if_pangram(sentence: str) -> bool:
    return all(letter in sentence for letter in "abcdefghijklmnopqrstuvwxyz")
