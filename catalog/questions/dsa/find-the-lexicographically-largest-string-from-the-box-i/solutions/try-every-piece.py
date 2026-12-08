def answer_string(word: str, num_friends: int) -> str:
    n = len(word)
    best = ""
    for i in range(n):
        for j in range(i + 1, n + 1):
            before, after = i, n - j
            # The letters before the piece hold 1 to `before` pieces (none when empty); likewise after it.
            fewest = (before > 0) + (after > 0)
            most = before + after
            if fewest <= num_friends - 1 <= most and word[i:j] > best:
                best = word[i:j]
    return best
