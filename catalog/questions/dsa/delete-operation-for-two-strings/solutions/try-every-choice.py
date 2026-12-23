import sys


def min_distance(word1: str, word2: str) -> int:
    sys.setrecursionlimit(10000)

    # The fewest steps that make word1 from letter i on and word2 from letter j on equal.
    def go(i, j):
        if i == len(word1):
            fewest = len(word2) - j  # delete every letter left in word2
        elif j == len(word2):
            fewest = len(word1) - i  # delete every letter left in word1
        elif word1[i] == word2[j]:
            move = "keep"
            fewest = go(i + 1, j + 1)
        else:
            move = "word1"
            drop1 = go(i + 1, j)
            move = "word2"
            drop2 = go(i, j + 1)
            fewest = 1 + min(drop1, drop2)
        return fewest

    answer = go(0, 0)
    return answer
