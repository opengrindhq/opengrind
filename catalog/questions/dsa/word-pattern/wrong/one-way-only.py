def word_pattern(pattern: str, s: str) -> bool:
    # Wrong on purpose: each letter is checked against its word, but a word is never checked against its letters.
    words = s.split(" ")
    if len(words) != len(pattern):
        return False
    letter_to_word = {}
    for letter, word in zip(pattern, words):
        if letter_to_word.setdefault(letter, word) != word:
            return False
    return True
