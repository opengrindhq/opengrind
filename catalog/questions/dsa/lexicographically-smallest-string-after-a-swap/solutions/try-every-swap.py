def get_smallest_string(s):
    best = s
    for i in range(len(s) - 1):
        left, right = s[i], s[i + 1]
        same_parity = (int(left) - int(right)) % 2 == 0
        candidate = s
        if same_parity:
            candidate = s[:i] + right + left + s[i + 2:]
        best = min(best, candidate)
    return best
