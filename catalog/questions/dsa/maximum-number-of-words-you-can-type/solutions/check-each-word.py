def can_be_typed_words(text: str, broken_letters: str) -> int:
    broken = set(broken_letters)
    typed = 0
    for word in text.split(" "):
        if not any(letter in broken for letter in word):
            typed += 1
    return typed
