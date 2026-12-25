def find_and_replace_pattern(words: list[str], pattern: str) -> list[str]:
    out = []
    n = len(pattern)
    for word in words:
        ok = True
        for i in range(n):
            for j in range(i + 1, n):
                same_in_pattern = pattern[i] == pattern[j]
                same_in_word = word[i] == word[j]
                if same_in_pattern != same_in_word:
                    ok = False
                    break
            if not ok:
                break
        if ok:
            out.append(word)
    return out
