def longest_common_subsequence(text1: str, text2: str) -> int:
    n = len(text2)
    above = [0] * (n + 1)
    for a in text1:
        row = [0] * (n + 1)
        for j in range(1, n + 1):
            if a == text2[j - 1]:
                row[j] = above[j - 1] + 1
            elif above[j] >= row[j - 1]:
                row[j] = above[j]
            else:
                row[j] = row[j - 1]
        above = row
    return above[n]
