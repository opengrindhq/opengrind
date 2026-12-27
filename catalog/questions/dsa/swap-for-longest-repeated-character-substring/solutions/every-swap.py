from itertools import groupby


def max_rep_opt1(text: str) -> int:
    letters = list(text)
    n = len(letters)
    best = 0
    for i in range(n):
        runs = [0] * n  # runs[j]: the longest run after swapping positions i and j
        for j in range(i, n):  # j == i leaves the text as it is
            letters[i], letters[j] = letters[j], letters[i]
            runs[j] = max(len(list(same)) for _, same in groupby(letters))
            letters[i], letters[j] = letters[j], letters[i]  # swap back
        top = max(runs)
        best = max(best, top)
    return best
