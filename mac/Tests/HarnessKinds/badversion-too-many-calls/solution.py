def first_bad(n):
    v = 1
    while not is_bad_version(v):
        v += 1
    return v
