def longest_common_substring(str1: str, str2: str) -> int:
    best = 0
    for i in range(len(str1)):
        for j in range(len(str2)):
            k = 0
            while i + k < len(str1) and j + k < len(str2) and str1[i + k] == str2[j + k]:
                k += 1
            best = max(best, k)
    return best
