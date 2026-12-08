def smallest_word(str1: str, str2: str) -> str:
    n, m = len(str1), len(str2)
    size = n + m - 1
    word = ["a"] * size
    fixed = [False] * size
    # Every T clue fixes its whole window. Two clues that disagree make the answer impossible.
    for i in range(n):
        if str1[i] == "T":
            for j in range(m):
                p = i + j
                if fixed[p] and word[p] != str2[j]:
                    return ""
                word[p] = str2[j]
                fixed[p] = True
    # A F clue fails only when its window spells str2. Break it at its last free letter, which is
    # the smallest change to the word.
    for i in range(n):
        if str1[i] == "F" and word[i:i + m] == list(str2):
            for p in range(i + m - 1, i - 1, -1):
                if not fixed[p]:
                    word[p] = "b"
                    fixed[p] = True
                    break
            else:
                return ""
    return "".join(word)
