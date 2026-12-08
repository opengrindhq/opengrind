def find_l_u_slength(a, b):
    if len(a) == len(b):
        return -1
    return max(len(a), len(b))
