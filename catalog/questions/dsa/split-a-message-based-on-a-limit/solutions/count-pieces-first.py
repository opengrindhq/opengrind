def split_message(message: str, limit: int) -> list[str]:
    total = len(message)
    digit_sum = 0  # digits in the piece numbers 1 to k - 1
    for k in range(1, total + 1):
        if k > 1:
            digit_sum += len(str(k - 1))
        width_k = len(str(k))
        # Piece i carries the tag "<i/k>", which is 3 + digits(i) + digits(k) characters.
        # Pieces 1 to k - 1 are exactly full, so the widest tag, piece k - 1's, must leave room for a letter.
        if k > 1 and limit - 3 - width_k - len(str(k - 1)) < 1:
            continue
        full_letters = (k - 1) * (limit - 3 - width_k) - digit_sum
        last_room = limit - 3 - 2 * width_k
        capacity = full_letters + last_room
        # The last piece must get at least one letter, and no more than it has room for.
        if full_letters < total <= capacity:
            pieces = []
            start = 0
            for i in range(1, k):
                size = limit - 3 - width_k - len(str(i))
                letters = message[start:start + size]
                piece = letters + f"<{i}/{k}>"
                pieces.append(piece)
                start += size
            letters = message[start:]
            piece = letters + f"<{k}/{k}>"
            pieces.append(piece)
            return pieces
    return []
