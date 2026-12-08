def get_smallest_string(s):
    best = s
    for i in range(len(s) - 1):
        if (int(s[i]) - int(s[i + 1])) % 2 == 0:
            best = min(best, s[:i] + s[i + 1] + s[i] + s[i + 2:])
    return best
