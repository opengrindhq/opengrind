def answer_string(word: str, num_friends: int) -> str:
    # Wrong on purpose: returns the largest suffix, ignoring that the other friends need pieces too.
    return max(word[i:] for i in range(len(word)))
