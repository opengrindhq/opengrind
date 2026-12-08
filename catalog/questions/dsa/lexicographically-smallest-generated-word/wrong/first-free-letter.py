def smallest_word(str1: str, str2: str) -> str:
    # Wrong on purpose: breaks a matching window at its first free letter instead of its last.
    n, m = len(str1), len(str2)
    size = n + m - 1
    word = ["a"] * size
    fixed = [False] * size
    for i in range(n):
        if str1[i] == "T":
            for j in range(m):
                p = i + j
                if fixed[p] and word[p] != str2[j]:
                    return ""
                word[p] = str2[j]
                fixed[p] = True
    for i in range(n):
        if str1[i] == "F" and word[i:i + m] == list(str2):
            for p in range(i, i + m):
                if not fixed[p]:
                    word[p] = "b"
                    fixed[p] = True
                    break
            else:
                return ""
    return "".join(word)
