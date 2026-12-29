def can_be_typed_words(text: str, broken_letters: str) -> int:
    broken = set(broken_letters)
    typed = 0
    words = text.split(" ")
    for word in words:
        can_type = True
        for letter in word:
            if letter in broken:
                can_type = False
                break
        if can_type:
            typed += 1
    return typed
