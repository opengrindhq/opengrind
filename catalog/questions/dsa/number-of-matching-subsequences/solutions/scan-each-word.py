def num_matching_subseq(s: str, words: list[str]) -> int:
    count = 0
    for word in words:
        matched = 0
        for ch in s:
            if matched < len(word) and ch == word[matched]:
                matched += 1
        if matched == len(word):
            count += 1
    return count
