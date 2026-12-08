def word_count(start_words: list[str], target_words: list[str]) -> int:
    starts = {"".join(sorted(word)) for word in start_words}
    count = 0
    for word in target_words:
        for i in range(len(word)):
            if "".join(sorted(word[:i] + word[i + 1:])) in starts:
                count += 1
                break
    return count
