def shortest_common_supersequence(str1: str, str2: str) -> str:
    # Mistake: only the overlap where str1 ends and str2 begins is ever shared.
    for k in range(min(len(str1), len(str2)), -1, -1):
        if str1[len(str1) - k:] == str2[:k]:
            return str1 + str2[k:]
    return str1 + str2
