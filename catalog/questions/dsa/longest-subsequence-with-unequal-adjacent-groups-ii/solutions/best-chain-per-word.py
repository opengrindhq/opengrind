def get_words_in_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    # best[i] is the length of the longest valid chain that ends at word i. before[i] is the word just before it.
    n = len(words)
    best = [1] * n
    before = [-1] * n
    for i in range(n):
        for j in range(i):
            if best[j] + 1 > best[i] and groups[j] != groups[i] and len(words[j]) == len(words[i]):
                if sum(a != b for a, b in zip(words[j], words[i])) == 1:
                    best[i] = best[j] + 1
                    before[i] = j
    end = max(range(n), key=lambda i: best[i])
    picked = []
    while end != -1:
        picked.append(words[end])
        end = before[end]
    return picked[::-1]
