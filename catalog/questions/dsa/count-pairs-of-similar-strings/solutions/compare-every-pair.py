def letters_of(word: str) -> str:
    # Each letter once, in alphabetical order: "pool" gives "lop".
    return "".join(sorted(set(word)))


def similar_pairs(words: list[str]) -> int:
    pairs = 0
    for i in range(len(words) - 1):
        for j in range(i + 1, len(words)):
            left = letters_of(words[i])
            right = letters_of(words[j])
            if left == right:
                pairs += 1
    return pairs
