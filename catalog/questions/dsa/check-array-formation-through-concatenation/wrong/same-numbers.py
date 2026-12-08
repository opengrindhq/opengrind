def can_form_array(arr, pieces):
    # Wrong on purpose: only the set of numbers is compared, so the order is ignored.
    flat = []
    for piece in pieces:
        flat.extend(piece)
    return sorted(flat) == sorted(arr)
