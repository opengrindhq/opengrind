def min_distance(word1: str, word2: str) -> int:
    # The fewest changes that turn word1 from letter i on into word2 from letter j on.
    def go(i, j):
        if i == len(word1):
            fewest = len(word2) - j  # add every letter still wanted
        elif j == len(word2):
            fewest = len(word1) - i  # remove every letter still there
        elif word1[i] == word2[j]:
            move = "keep"
            fewest = go(i + 1, j + 1)
        else:
            move = "remove"
            remove = go(i + 1, j)
            move = "add"
            add = go(i, j + 1)
            move = "swap"
            swap = go(i + 1, j + 1)
            fewest = 1 + min(remove, add, swap)
        return fewest

    answer = go(0, 0)
    return answer
