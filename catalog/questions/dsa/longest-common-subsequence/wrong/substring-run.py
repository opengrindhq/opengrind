def longest_common_subsequence(text1: str, text2: str) -> int:
    # Wrong on purpose: finds the longest run of letters that sits side by side in both words.
    best = 0
    for i in range(len(text1)):
        for j in range(len(text2)):
            k = 0
            while i + k < len(text1) and j + k < len(text2) and text1[i + k] == text2[j + k]:
                k += 1
            best = max(best, k)
    return best
