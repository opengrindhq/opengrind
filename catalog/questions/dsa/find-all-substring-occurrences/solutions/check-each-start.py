def find_all_occurrences(s: str, words: list[str]) -> list[list[int]]:
    n = len(s)
    result = []
    for word in words:
        m = len(word)
        last = n - m  # the last start that leaves room for the word
        hits = []
        for start in range(last + 1):
            k = 0
            while k < m and s[start + k] == word[k]:
                k += 1
            if k == m:
                hits.append(start)
        result.append(hits)
    return result
