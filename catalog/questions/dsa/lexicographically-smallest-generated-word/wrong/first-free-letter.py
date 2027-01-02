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
        window = "".join(word[i:i + m])
        if str1[i] == "F" and window == str2:
            first = i
            while first < i + m and fixed[first]:
                first += 1
            if first == i + m:
                return ""
            word[first] = "b"
            fixed[first] = True
    return "".join(word)
