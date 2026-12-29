def can_be_typed_words(text: str, broken_letters: str) -> int:
    typed = 0
    words = text.split(" ")
    for word in words:
        can_type = True
        for letter in word:
            for key in broken_letters:
                if key == letter:
                    can_type = False
                    break
            if not can_type:
                break
        if can_type:
            typed += 1
    return typed
