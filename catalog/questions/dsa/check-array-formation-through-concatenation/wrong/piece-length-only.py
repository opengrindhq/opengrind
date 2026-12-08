def can_form_array(arr, pieces):
    # Wrong on purpose: the piece at each spot is skipped by its length, and its numbers are never compared.
    by_first = {}
    for piece in pieces:
        by_first[piece[0]] = piece

    i = 0
    while i < len(arr):
        piece = by_first.get(arr[i])
        if piece is None:
            return False
        i += len(piece)
    return True
