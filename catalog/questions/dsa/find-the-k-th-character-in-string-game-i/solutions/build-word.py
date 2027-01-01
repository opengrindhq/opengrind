def kth_character(k: int) -> str:
    word = "a"
    while len(word) < k:
        size = len(word)
        for i in range(size):
            shift = (ord(word[i]) - ord("a") + 1) % 26  # z wraps around to a
            word += chr(ord("a") + shift)
    return word[k - 1]
