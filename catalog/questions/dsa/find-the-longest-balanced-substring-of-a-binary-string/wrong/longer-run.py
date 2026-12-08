def find_the_longest_balanced_substring(s: str) -> int:
    # Wrong on purpose: uses the longer block of each zero-then-one pair instead of the shorter.
    runs = []
    for ch in s:
        if runs and runs[-1][0] == ch:
            runs[-1][1] += 1
        else:
            runs.append([ch, 1])
    best = 0
    for (left_ch, left_len), (right_ch, right_len) in zip(runs, runs[1:]):
        if left_ch == "0" and right_ch == "1":
            best = max(best, 2 * max(left_len, right_len))
    return best
