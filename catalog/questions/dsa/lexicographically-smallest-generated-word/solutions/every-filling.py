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
    free = [p for p in range(size) if not fixed[p]]
    # Fill the free letters with a's and b's, in dictionary order, until no F window spells str2.
    while True:
        tried = "".join(word)
        broken = 0
        while broken < n and (str1[broken] == "T" or tried[broken:broken + m] != str2):
            broken += 1
        if broken == n:
            return tried
        k = len(free) - 1
        while k >= 0 and word[free[k]] == "b":
            word[free[k]] = "a"
            k -= 1
        if k < 0:
            return ""
        word[free[k]] = "b"
