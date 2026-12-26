def count_palindrome_words(s: str) -> int:
    # Wrong on purpose: splits on single spaces, so an empty piece counts as a palindrome.
    count = 0
    pieces = s.split(" ")
    for piece in pieces:
        backwards = piece.lower()[::-1]
        if piece.lower() == backwards:
            count += 1
    return count
