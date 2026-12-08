def smallest_beautiful_string(s, k):
    # Wrong on purpose: a new letter is only checked against the letter just before it, so a repeat two letters back slips in.
    t = [ord(ch) - 97 for ch in s]
    n = len(t)
    for i in range(n - 1, -1, -1):
        for c in range(t[i] + 1, k):
            if i >= 1 and c == t[i - 1]:
                continue
            t[i] = c
            for j in range(i + 1, n):
                t[j] = next(d for d in range(k) if d != t[j - 1])
            return "".join(chr(97 + x) for x in t)
    return ""
