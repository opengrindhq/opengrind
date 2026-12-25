def num_ways(words: list[str], target: str) -> int:
    mod = 10**9 + 7
    width = len(words[0])
    # letter_count[k][code]: how many words hold that letter in column k.
    letter_count = [[0] * 26 for _ in range(width)]
    for word in words:
        for k, letter in enumerate(word):
            letter_count[k][ord(letter) - 97] += 1
    # ends[k]: how many ways there are to spell the letters so far, with the latest one taken from column k.
    first = ord(target[0]) - 97
    ends = [letter_count[k][first] for k in range(width)]
    for ch in target[1:]:
        code = ord(ch) - 97
        new_ends = []
        for k in range(width):
            # A column can only follow the columns before it, so add up all of those again for each column.
            total = 0
            for j in range(k):
                total += ends[j]
            count = letter_count[k][code]
            new_ends.append(total * count % mod)
        ends = new_ends
    answer = sum(ends) % mod
    return answer
