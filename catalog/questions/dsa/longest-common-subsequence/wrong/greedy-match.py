def longest_common_subsequence(text1: str, text2: str) -> int:
    # Wrong on purpose: match each letter to the next equal letter of text2 as soon as one exists.
    count = 0
    pos = 0
    for ch in text1:
        found = text2.find(ch, pos)
        if found != -1:
            count += 1
            pos = found + 1
    return count
