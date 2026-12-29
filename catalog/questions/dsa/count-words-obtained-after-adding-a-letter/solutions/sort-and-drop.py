def word_count(start_words: list[str], target_words: list[str]) -> int:
    starts = set()
    for word in start_words:
        starts.add("".join(sorted(word)))
    count = 0
    for word in target_words:
        for i in range(len(word)):
            left = word[:i] + word[i + 1:]
            rest = "".join(sorted(left))
            if rest in starts:
                count += 1
                break
    return count
