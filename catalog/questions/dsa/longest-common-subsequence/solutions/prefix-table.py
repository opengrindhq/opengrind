def longest_common_subsequence(text1: str, text2: str) -> int:
    m, n = len(text1), len(text2)
    # above[j]: the answer for the first i - 1 letters of text1 and the first j of text2.
    # An empty beginning shares nothing, so the row before the first letter is all 0.
    above = [0] * (n + 1)
    for i in range(1, m + 1):
        a = text1[i - 1]
        row = [0] * (n + 1)
        for j in range(1, n + 1):
            b = text2[j - 1]
            diag, up, left = above[j - 1], above[j], row[j - 1]
            if a == b:
                # Both beginnings end in the same letter: end the shared letters with it.
                row[j] = diag + 1
            elif up >= left:
                # The letters differ, so one is not used: drop a (up) or drop b (left).
                row[j] = up
            else:
                row[j] = left
        above = row
    return above[n]
