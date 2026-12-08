def can_be_typed_words(text: str, broken_letters: str) -> int:
    # Wrong on purpose: a word is tested only when a space closes it, so the last word is never counted.
    broken = set(broken_letters)
    typed = 0
    word = ""
    for ch in text:
        if ch == " ":
            if not any(letter in broken for letter in word):
                typed += 1
            word = ""
        else:
            word += ch
    return typed
