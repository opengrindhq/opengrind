def find_the_longest_balanced_substring(s: str) -> int:
    runs = []  # the blocks of equal characters, each as [character, length]
    for ch in s:
        if runs and runs[-1][0] == ch:
            runs[-1][1] += 1
        else:
            runs.append([ch, 1])
    best = 0
    for i in range(len(runs) - 1):
        left_ch, left_len = runs[i]
        right_ch, right_len = runs[i + 1]
        if left_ch == "0" and right_ch == "1":
            shorter = min(left_len, right_len)
            best = max(best, 2 * shorter)
    return best
