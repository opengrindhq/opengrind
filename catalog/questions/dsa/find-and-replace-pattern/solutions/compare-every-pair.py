def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    def matches(word: str) -> bool:
        n = len(pattern)
        for i in range(n):
            for j in range(i + 1, n):
                if (pattern[i] == pattern[j]) != (word[i] == word[j]):
                    return False
        return True

    return [w for w in words if matches(w)]
