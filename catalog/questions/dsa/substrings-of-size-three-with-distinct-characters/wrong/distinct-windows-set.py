def count_good_substrings(s):
    seen = set()
    for i in range(len(s) - 2):
        w = s[i:i + 3]
        if len(set(w)) == 3:
            seen.add(w)
    return len(seen)
