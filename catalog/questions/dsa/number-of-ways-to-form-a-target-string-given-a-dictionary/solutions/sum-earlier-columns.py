def num_ways(words: list[str], target: str) -> int:
    mod = 10**9 + 7
    width = len(words[0])
    letter_count = [[0] * 26 for _ in range(width)]
    for word in words:
        for k, ch in enumerate(word):
            letter_count[k][ord(ch) - 97] += 1
    # ends[k]: how many ways there are to spell the letters so far, with the latest one taken from column k.
    ends = [letter_count[k][ord(target[0]) - 97] for k in range(width)]
    for ch in target[1:]:
        code = ord(ch) - 97
        new_ends = []
        for k in range(width):
            # A column can only follow the columns before it, so add up all of those again for each column.
            total = 0
            for j in range(k):
                total += ends[j]
            new_ends.append(letter_count[k][code] * total % mod)
        ends = new_ends
    return sum(ends) % mod
