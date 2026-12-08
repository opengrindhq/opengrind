def is_subseq(s1, s2):
    it = iter(s2)
    return all(c in it for c in s1)


def find_l_u_slength(a, b):
    if a == b:
        return -1
    if len(a) < len(b) and is_subseq(a, b):
        return -1
    if len(b) < len(a) and is_subseq(b, a):
        return -1
    return max(len(a), len(b))
