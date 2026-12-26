def max_active_sections_after_trade(s: str, queries: list[list[int]]) -> list[int]:
    total = s.count("1")
    answers = []
    for l, r in queries:
        t = "1" + s[l:r + 1] + "1"
        blocks = []  # (character, length) of each block of t
        i = 0
        while i < len(t):
            j = i
            while j + 1 < len(t) and t[j + 1] == t[i]:
                j += 1
            blocks.append((t[i], j - i + 1))
            i = j + 1
        gain = 0
        # Blocks alternate, so a block of ones in the middle has zeros on both sides.
        for k in range(1, len(blocks) - 1):
            if blocks[k][0] == "1":
                left = blocks[k - 1][1]
                right = blocks[k + 1][1]
                gain = max(gain, left + right)
        answers.append(total + gain)
    return answers
