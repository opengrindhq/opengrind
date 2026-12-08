def strange_printer(s):
    # Wrong on purpose: one turn for each block of equal letters.
    return 1 + sum(1 for i in range(1, len(s)) if s[i] != s[i - 1])
