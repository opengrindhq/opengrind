def balanced_string(s: str) -> int:
    n = len(s)
    target = n // 4
    # How many extra copies of each over-used letter the overwritten stretch has to hold.
    surplus = {}
    for letter in "QWER":
        have = s.count(letter)
        extra = have - target
        if extra > 0:
            surplus[letter] = extra
    if not surplus:
        return 0
    inside = {letter: 0 for letter in surplus}
    best = n
    left = 0
    for right, ch in enumerate(s):
        if ch in inside:
            inside[ch] += 1
        while True:
            length = right - left + 1
            # Extra copies the window still lacks, over all the over-used letters.
            missing = sum(max(0, surplus[c] - inside[c]) for c in surplus)
            if missing > 0:
                break
            best = min(best, length)
            dropped = s[left]
            if dropped in inside:
                inside[dropped] -= 1
            left += 1
    return best
