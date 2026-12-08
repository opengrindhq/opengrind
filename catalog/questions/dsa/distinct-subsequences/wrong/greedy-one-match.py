def num_distinct(s, t):
    # Wrong on purpose: matches t against s once, taking each letter at its first possible place.
    j = 0
    for ch in s:
        if j < len(t) and ch == t[j]:
            j += 1
    return 1 if j == len(t) else 0
