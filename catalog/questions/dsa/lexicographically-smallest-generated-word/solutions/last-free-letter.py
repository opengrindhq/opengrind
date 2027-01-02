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
    # An F clue fails only when its window spells str2. Break it at its last free letter, which is
    # the smallest change to the word.
    for i in range(n):
        window = "".join(word[i:i + m])
        if str1[i] == "F" and window == str2:
            last = i + m - 1
            while last >= i and fixed[last]:
                last -= 1
            if last < i:
                return ""
            word[last] = "b"
            fixed[last] = True
    return "".join(word)
