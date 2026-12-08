def can_form_array(arr, pieces):
    by_first = {}
    for piece in pieces:
        by_first[piece[0]] = piece

    i = 0
    while i < len(arr):
        piece = by_first.get(arr[i])
        if piece is None or arr[i:i + len(piece)] != piece:
            return False
        i += len(piece)
    return True
