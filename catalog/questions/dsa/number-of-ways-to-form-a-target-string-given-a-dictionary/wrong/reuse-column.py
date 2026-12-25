def num_ways(words: list[str], target: str) -> int:
    # Wrong on purpose: the prefixes are updated shortest first, so one column can give two letters in a row.
    mod = 10**9 + 7
    m = len(target)
    ways = [0] * (m + 1)
    ways[0] = 1
    for k in range(len(words[0])):
        letter_count = [0] * 26
        for word in words:
            letter_count[ord(word[k]) - 97] += 1
        for i in range(1, m + 1):
            ways[i] = (ways[i] + ways[i - 1] * letter_count[ord(target[i - 1]) - 97]) % mod
    return ways[m]
