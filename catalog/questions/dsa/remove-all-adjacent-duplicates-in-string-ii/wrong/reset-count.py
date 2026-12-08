def remove_duplicates(s, k):
    kept = []
    count = 0
    for ch in s:
        if kept and kept[-1] == ch:
            count += 1
        else:
            count = 1
        kept.append(ch)
        if count == k:
            del kept[-k:]
            count = 0
    return "".join(kept)
