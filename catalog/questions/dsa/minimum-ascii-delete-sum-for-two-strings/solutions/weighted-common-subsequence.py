def minimum_delete_sum(s1: str, s2: str) -> int:
    m, n = len(s1), len(s2)
    total = sum(map(ord, s1)) + sum(map(ord, s2))
    # above[j]: the most value the first i - 1 letters of s1 and the first j letters of s2 can both keep.
    above = [0] * (n + 1)
    for i in range(1, m + 1):
        a = s1[i - 1]
        value = ord(a)
        row = [0] * (n + 1)
        for j in range(1, n + 1):
            b = s2[j - 1]
            diag, up, left = above[j - 1], above[j], row[j - 1]
            if a == b:
                # Keep the pair: it adds its value to the best without both letters.
                row[j] = diag + value
            else:
                # They can't be kept as a pair: leave out a (up) or leave out b (left).
                row[j] = max(up, left)
        above = row
    # A kept letter is saved in both strings, so its value comes off the total twice.
    return total - 2 * above[n]
