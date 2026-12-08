def smallest_beautiful_string(s, k):
    t = [ord(ch) - 97 for ch in s]
    n = len(t)
    # The last position that can take a larger letter gives the longest shared prefix, so it is the one to change.
    for i in range(n - 1, -1, -1):
        for c in range(t[i] + 1, k):
            if (i >= 1 and c == t[i - 1]) or (i >= 2 and c == t[i - 2]):
                continue
            t[i] = c
            for j in range(i + 1, n):
                # k >= 4 leaves at least two letters, so one always avoids the two before it.
                t[j] = next(d for d in range(k) if d != t[j - 1] and (j < 2 or d != t[j - 2]))
            return "".join(chr(97 + x) for x in t)
    return ""
