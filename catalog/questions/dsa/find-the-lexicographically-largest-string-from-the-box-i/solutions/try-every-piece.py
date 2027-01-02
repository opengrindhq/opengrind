def answer_string(word: str, num_friends: int) -> str:
    n = len(word)
    others = num_friends - 1
    best = ""
    for i in range(n):
        for j in range(i + 1, n + 1):
            before, after = i, n - j
            # A side with letters needs at least one friend, and every friend needs at least one letter.
            fewest = (before > 0) + (after > 0)
            most = before + after
            if fewest <= others <= most and word[i:j] > best:
                best = word[i:j]
    return best
