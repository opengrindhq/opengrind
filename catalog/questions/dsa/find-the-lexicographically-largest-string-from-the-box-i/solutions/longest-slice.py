def answer_string(word: str, num_friends: int) -> str:
    if num_friends == 1:
        return word
    n = len(word)
    longest = n - num_friends + 1
    best = ""
    for i in range(n):
        end = min(n, i + longest)
        piece = word[i:end]
        if piece > best:
            best = piece
    return best
