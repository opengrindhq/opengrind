def sort_words(sentence: str) -> list[str]:
    # Wrong on purpose: the sign of consonants minus vowels is kept.
    vowels = 'aeiou'
    def key(word):
        v = sum(1 for ch in word if ch in vowels)
        return (len(word) - 2 * v, word)
    return sorted(sentence.split(), key=key)
