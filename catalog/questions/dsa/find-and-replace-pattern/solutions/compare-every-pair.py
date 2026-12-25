def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    def matches(word: str) -> bool:
        n = len(pattern)
        for i in range(n):
            for j in range(i + 1, n):
                same_in_pattern = pattern[i] == pattern[j]
                same_in_word = word[i] == word[j]
                if same_in_pattern != same_in_word:
                    return False
        return True

    return [word for word in words if matches(word)]
