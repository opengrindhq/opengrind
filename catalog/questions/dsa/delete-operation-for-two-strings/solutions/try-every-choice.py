import sys


def min_distance(word1: str, word2: str) -> int:
    sys.setrecursionlimit(10000)

    def steps(i: int, j: int) -> int:
        if i == len(word1):
            return len(word2) - j
        if j == len(word2):
            return len(word1) - i
        if word1[i] == word2[j]:
            return steps(i + 1, j + 1)
        return 1 + min(steps(i + 1, j), steps(i, j + 1))

    return steps(0, 0)
