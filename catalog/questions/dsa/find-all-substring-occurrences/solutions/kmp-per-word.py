def find_all_occurrences(s: str, words: list[str]) -> list[list[int]]:
    result = []
    for word in words:
        m = len(word)
        fail = [0] * m
        k = 0
        for i in range(1, m):
            while k > 0 and word[i] != word[k]:
                k = fail[k - 1]
            if word[i] == word[k]:
                k += 1
            fail[i] = k
        hits = []
        k = 0
        for i, ch in enumerate(s):
            while k > 0 and ch != word[k]:
                k = fail[k - 1]
            if ch == word[k]:
                k += 1
            if k == m:
                hits.append(i - m + 1)
                k = fail[k - 1]
        result.append(hits)
    return result
