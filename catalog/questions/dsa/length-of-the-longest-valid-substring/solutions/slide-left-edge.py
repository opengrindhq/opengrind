def longest_valid_substring(word: str, forbidden: list[str]) -> int:
    banned = set(forbidden)
    longest_piece = max(len(piece) for piece in forbidden)
    start = 0  # the stretch runs from start to the current letter
    best = 0
    for end in range(len(word)):
        # Only the forbidden strings that end at this letter are new. The stretch must begin after the first letter of each one.
        for size in range(1, min(longest_piece, end + 1) + 1):
            if word[end - size + 1:end + 1] in banned:
                start = max(start, end - size + 2)
        best = max(best, end - start + 1)
    return best
