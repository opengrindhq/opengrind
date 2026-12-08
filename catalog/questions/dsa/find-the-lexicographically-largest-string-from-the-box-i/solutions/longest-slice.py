def answer_string(word: str, num_friends: int) -> str:
    if num_friends == 1:
        return word
    longest = len(word) - num_friends + 1
    return max(word[i:i + longest] for i in range(len(word)))
