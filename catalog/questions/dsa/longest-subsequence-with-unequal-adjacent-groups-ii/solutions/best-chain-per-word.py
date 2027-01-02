def get_words_in_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    n = len(words)
    # best[i] is the length of the longest valid chain that ends at word i.
    # prev[i] is the position of the word just before it in that chain, or -1.
    best = [1] * n
    prev = [-1] * n
    end, end_best = 0, 0
    for i in range(n):
        # Of the earlier words that may come right before word i, find the one with the longest chain.
        before, before_best = -1, 0
        for j in range(i):
            if groups[j] != groups[i] and one_letter_apart(words[j], words[i]):
                if best[j] > before_best:
                    before, before_best = j, best[j]
        best[i] = before_best + 1
        prev[i] = before
        if best[i] > end_best:
            end, end_best = i, best[i]
    # Walk back from the end of the longest chain.
    picked = []
    at = end
    while at != -1:
        picked.append(words[at])
        at = prev[at]
    return picked[::-1]


def one_letter_apart(a: str, b: str) -> bool:
    if len(a) != len(b):
        return False
    diff = 0
    for k in range(len(a)):
        if a[k] != b[k]:
            diff += 1
            if diff > 1:
                return False
    return diff == 1
