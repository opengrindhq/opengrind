def expressive_words(s: str, words: list[str]) -> int:
    n = len(s)
    count = 0
    for k, word in enumerate(words):
        m = len(word)
        i = j = 0
        ok = True
        while i < n and j < m:
            letter, other = s[i], word[j]
            if letter != other:
                ok = False
                break
            # Measure the run of this letter in s and in the word.
            i_end, j_end = i, j
            while i_end < n and s[i_end] == letter:
                i_end += 1
            while j_end < m and word[j_end] == letter:
                j_end += 1
            in_s, in_word = i_end - i, j_end - j
            # Equal runs match. Otherwise the word's run must grow to three or more letters.
            if in_word != in_s and (in_s < 3 or in_word > in_s):
                ok = False
                break
            i, j = i_end, j_end
        # Both strings must be used up: a leftover run has no partner.
        if ok and i == n and j == m:
            count += 1
    return count
