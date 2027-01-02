def longest_built_string(x, y, z):
    aa, bb, ab = x, y, z  # pieces left of each kind
    laid = []
    last = ""
    while True:
        if last == "AA":
            # Only BB can follow AA.
            piece = "BB" if bb > 0 else ""
        elif last == "" and y > x:
            # BB can only be first or follow an AA, so a spare BB goes first.
            piece = "BB"
        elif ab > 0:
            piece = "AB"
        elif aa > 0:
            piece = "AA"
        else:
            piece = ""
        if piece == "":
            break
        if piece == "AA":
            aa -= 1
        elif piece == "BB":
            bb -= 1
        else:
            ab -= 1
        laid.append(piece)
        last = piece
    return 2 * len(laid)
