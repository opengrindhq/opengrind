def count_good_substrings(s):
    seen = set()
    for i in range(len(s) - 2):
        window = s[i:i + 3]
        if len(set(window)) == 3:
            seen.add(window)
    return len(seen)
