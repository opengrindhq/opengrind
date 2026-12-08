def first_uniq_char(s):
    # Wrong on purpose: the answer is overwritten, so the last unique position wins.
    counts = {}
    for c in s:
        counts[c] = counts.get(c, 0) + 1
    answer = -1
    for i, c in enumerate(s):
        if counts[c] == 1:
            answer = i
    return answer
