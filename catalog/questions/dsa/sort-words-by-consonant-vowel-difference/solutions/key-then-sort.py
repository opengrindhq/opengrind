def sort_words(sentence: str) -> list[str]:
    vowels = 'aeiou'
    def key(word):
        v = sum(1 for ch in word if ch in vowels)
        return (abs(len(word) - 2 * v), word)
    return sorted(sentence.split(), key=key)
