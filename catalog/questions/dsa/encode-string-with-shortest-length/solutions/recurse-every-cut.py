def encode_string(s: str) -> str:
    def shortest(piece: str) -> str:
        size = len(piece)
        best = piece
        # Cut the piece in two, and encode each side on its own.
        for cut in range(1, size):
            left = shortest(piece[:cut])
            right = shortest(piece[cut:])
            joined = left + right
            if len(joined) < len(best):
                best = joined
        # Write the whole piece as one part, repeated.
        for part in range(1, size):
            if size % part == 0 and piece[:part] * (size // part) == piece:
                repeated = f"{size // part}[{shortest(piece[:part])}]"
                if len(repeated) < len(best):
                    best = repeated
        return best

    return shortest(s)
