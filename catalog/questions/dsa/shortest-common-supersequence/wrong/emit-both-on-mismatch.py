def shortest_common_supersequence(str1: str, str2: str) -> str:
    out = []
    i = j = 0
    while i < len(str1) and j < len(str2):
        if str1[i] == str2[j]:
            out.append(str1[i])
        else:
            # Mistake: writes both letters on a mismatch, so shared letters later on can't be reused.
            out.append(str1[i])
            out.append(str2[j])
        i += 1
        j += 1
    out.append(str1[i:])
    out.append(str2[j:])
    return "".join(out)
