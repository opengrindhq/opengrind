def check_zero_ones(s: str) -> bool:
    # Wrong on purpose: a tie between the longest blocks counts as true.
    longest = {"0": 0, "1": 0}
    run = 0
    prev = ""
    for ch in s:
        run = run + 1 if ch == prev else 1
        prev = ch
        longest[ch] = max(longest[ch], run)
    return longest["1"] >= longest["0"]
