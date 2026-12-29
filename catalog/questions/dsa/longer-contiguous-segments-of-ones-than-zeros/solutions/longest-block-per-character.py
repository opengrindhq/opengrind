def check_zero_ones(s: str) -> bool:
    longest = [0, 0]
    run = 0
    prev = ""
    for i in range(len(s)):
        ch = s[i]
        # A match grows the block; a different character is the first of a new one.
        run = run + 1 if ch == prev else 1
        prev = ch
        k = int(ch)
        longest[k] = max(longest[k], run)
    return longest[1] > longest[0]
