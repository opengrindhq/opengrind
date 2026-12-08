def remove_duplicates(s, k):
    letters, counts = [], []
    for ch in s:
        if letters and letters[-1] == ch:
            counts[-1] += 1
            if counts[-1] == k:
                letters.pop()
                counts.pop()
        else:
            letters.append(ch)
            counts.append(1)
    return "".join(c * n for c, n in zip(letters, counts))
