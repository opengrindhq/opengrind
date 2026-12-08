def valid_substring_count(word1, word2):
    needed = set(word2)
    n = len(word1)
    counts = {}
    covered = 0
    total = 0
    right = 0
    for left in range(n):
        while right < n and covered < len(needed):
            ch = word1[right]
            if ch in needed:
                counts[ch] = counts.get(ch, 0) + 1
                if counts[ch] == 1:
                    covered += 1
            right += 1
        if covered == len(needed):
            total += n - right + 1
        ch = word1[left]
        if ch in needed:
            counts[ch] -= 1
            if counts[ch] == 0:
                covered -= 1
    return total
