def encode_string(s: str) -> str:
    n = len(s)
    # best[i][j] is the shortest encoding of s[i..j].
    best = [[""] * n for _ in range(n)]
    for j in range(n):
        best[j][j] = s[j]
        for i in range(j - 1, -1, -1):
            piece = s[i:j + 1]
            size = len(piece)
            form = piece
            for k in range(i, j):
                join = best[i][k] + best[k + 1][j]  # cut after place k
                if len(join) < len(form):
                    form = join
            # Where the piece first shows up again in itself written twice: its shortest repeating part.
            part = (piece + piece).find(piece, 1)
            if part < size:
                repeated = f"{size // part}[{best[i][i + part - 1]}]"
                if len(repeated) < len(form):
                    form = repeated
            best[i][j] = form
    return best[0][n - 1]
