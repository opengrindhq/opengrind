def smallest_beautiful_string(s, k):
    t = [ord(ch) - 97 for ch in s]
    n = len(t)
    # The last position that can take a later letter keeps the most of s, so it is the one to change.
    for i in range(n - 1, -1, -1):
        old = t[i]
        one_back = t[i - 1] if i >= 1 else -1
        two_back = t[i - 2] if i >= 2 else -1
        for c in range(old + 1, k):
            if c != one_back and c != two_back:
                t[i] = c
                for j in range(i + 1, n):
                    prev_one = t[j - 1]
                    prev_two = t[j - 2] if j >= 2 else -1
                    # At most two letters are ruled out and k >= 4, so this always finds one.
                    for d in range(k):
                        if d != prev_one and d != prev_two:
                            t[j] = d
                            break
                return "".join(chr(97 + x) for x in t)
    return ""
