def longest_sorted_substring(s: str) -> int:
    n = len(s)
    best = 0
    for start in range(n):
        built = ""  # the longest run that begins at start
        i = start   # the first position not in the run yet
        while i < n:
            has_one = built != "" and built[-1] == '1'
            mixed = s[i] != s[i ^ 1]  # i ^ 1 is the other position of the pair
            if mixed and i % 2 == 1:  # only at the start: begin with the pair's 0
                built += '0'
                i += 1
            elif mixed and has_one:  # its 1 fits, its 0 doesn't
                built += '1'
                i += 1
                break
            elif mixed:
                built += "01"
                i += 2
            elif has_one and s[i] == '0':
                break
            else:
                built += s[i]
                i += 1
        length = len(built)
        best = max(best, length)
    return best
