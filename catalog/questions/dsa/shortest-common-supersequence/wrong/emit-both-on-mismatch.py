def shortest_common_supersequence(str1: str, str2: str) -> str:
    out = []
    i = j = 0
    while i < len(str1) and j < len(str2):
        a, b = str1[i], str2[j]
        if a == b:
            out.append(a)
        else:
            # Mistake: writes both letters on a mismatch, so shared letters later on can't be reused.
            out.append(a)
            out.append(b)
        i += 1
        j += 1
    rest = str1[i:] + str2[j:]
    out.extend(rest)
    return "".join(out)
