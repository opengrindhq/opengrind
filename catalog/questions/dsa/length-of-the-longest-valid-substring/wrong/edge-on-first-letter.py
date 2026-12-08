def longest_valid_substring(word: str, forbidden: list[str]) -> int:
    # Wrong on purpose: the left edge lands on the first letter of the forbidden string, so that letter stays in the stretch.
    banned = set(forbidden)
    longest_piece = max(len(piece) for piece in forbidden)
    start = 0
    best = 0
    for end in range(len(word)):
        for size in range(1, min(longest_piece, end + 1) + 1):
            if word[end - size + 1:end + 1] in banned:
                start = max(start, end - size + 1)
        best = max(best, end - start + 1)
    return best
