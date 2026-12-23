def is_interleave(s1, s2, s3):
    if len(s1) + len(s2) != len(s3):
        return False

    # With i letters of s1 and j letters of s2 used, can the letters left make the rest of s3?
    def search(i, j):
        k = i + j
        if k == len(s3):
            return True
        letter = s3[k]
        fits = False
        if i < len(s1) and s1[i] == letter:
            source = 's1'
            fits = search(i + 1, j)
        if not fits and j < len(s2) and s2[j] == letter:
            source = 's2'
            fits = search(i, j + 1)
        return fits

    answer = search(0, 0)
    return answer
