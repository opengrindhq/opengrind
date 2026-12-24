def num_matching_subseq(s: str, words: list[str]) -> int:
    count = 0
    for word in words:
        matched = 0
        for ch in s:
            needed = word[matched] if matched < len(word) else ""  # empty once the word is complete
            if ch == needed:
                matched += 1
        if matched == len(word):
            count += 1
    return count
