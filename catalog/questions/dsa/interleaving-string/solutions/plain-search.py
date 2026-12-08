def is_interleave(s1, s2, s3):
    if len(s1) + len(s2) != len(s3):
        return False

    def search(i, j):
        k = i + j
        if k == len(s3):
            return True
        if i < len(s1) and s1[i] == s3[k] and search(i + 1, j):
            return True
        return j < len(s2) and s2[j] == s3[k] and search(i, j + 1)

    return search(0, 0)
