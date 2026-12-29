def can_be_typed_words(text: str, broken_letters: str) -> int:
    # Wrong on purpose: only the first letter of each word is checked.
    return sum(1 for word in text.split(" ") if word[0] not in broken_letters)
