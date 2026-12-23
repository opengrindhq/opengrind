def longest_common_prefix(strs: list[str]) -> str:
    first = strs[0]
    for i in range(len(first)):
        letter = first[i]
        for row in range(len(strs)):
            word = strs[row]
            # This word has ended, or it has another letter here: no longer answer can work.
            if i >= len(word) or word[i] != letter:
                return first[:i]
    return first
