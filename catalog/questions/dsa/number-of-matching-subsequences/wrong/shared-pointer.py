def num_matching_subseq(s: str, words: list[str]) -> int:
    # Wrong on purpose: one pointer into s is shared by all the words.
    pos = 0
    count = 0
    for word in words:
        for ch in word:
            while pos < len(s) and s[pos] != ch:
                pos += 1
            if pos == len(s):
                break
            pos += 1
        else:
            count += 1
    return count
