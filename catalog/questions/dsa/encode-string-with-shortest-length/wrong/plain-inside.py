def encode_string(s: str) -> str:
    # Wrong on purpose: a repeat keeps its part as plain letters, so nothing is ever nested.
    n = len(s)
    best = [[""] * n for _ in range(n)]
    for j in range(n):
        best[j][j] = s[j]
        for i in range(j - 1, -1, -1):
            piece = s[i:j + 1]
            size = len(piece)
            form = piece
            for k in range(i, j):
                join = best[i][k] + best[k + 1][j]
                if len(join) < len(form):
                    form = join
            part = (piece + piece).find(piece, 1)
            if part < size:
                repeated = f"{size // part}[{piece[:part]}]"
                if len(repeated) < len(form):
                    form = repeated
            best[i][j] = form
    return best[0][n - 1]
