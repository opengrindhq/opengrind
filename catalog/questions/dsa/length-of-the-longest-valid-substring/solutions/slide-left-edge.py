def longest_valid_substring(word: str, forbidden: list[str]) -> int:
    banned = set(forbidden)
    longest_piece = max(len(piece) for piece in forbidden)
    start = 0  # the stretch runs from start to the current letter
    best = 0
    for end in range(len(word)):
        hit = -1  # where a forbidden string that ends here begins: the last such place, or -1 for none
        for size in range(1, min(longest_piece, end + 1) + 1):
            first = end - size + 1
            piece = word[first:end + 1]
            if piece in banned:
                hit = max(hit, first)
        start = max(start, hit + 1)
        length = end - start + 1
        best = max(best, length)
    return best
