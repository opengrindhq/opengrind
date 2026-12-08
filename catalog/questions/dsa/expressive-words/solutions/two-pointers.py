def expressive_words(s: str, words: list[str]) -> int:
    def stretchy(word: str) -> bool:
        i = j = 0
        n, m = len(s), len(word)
        while i < n and j < m:
            if s[i] != word[j]:
                return False
            # Measure the run of this letter in s and in the word.
            i_end, j_end = i, j
            while i_end < n and s[i_end] == s[i]:
                i_end += 1
            while j_end < m and word[j_end] == s[i]:
                j_end += 1
            in_word, in_s = j_end - j, i_end - i
            # Equal runs match. Otherwise the word's run must grow to three or more letters.
            if in_word != in_s and (in_s < 3 or in_word > in_s):
                return False
            i, j = i_end, j_end
        return i == n and j == m

    return sum(1 for word in words if stretchy(word))
