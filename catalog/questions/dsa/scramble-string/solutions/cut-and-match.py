def is_scramble(s1: str, s2: str) -> bool:
    n = len(s1)
    # memo[a][b][length]: can the piece of s1 starting at a become the piece of s2 starting at b?
    memo = [[[None] * (n + 1) for _ in range(n)] for _ in range(n)]

    def same(a: int, b: int, length: int) -> bool:
        if memo[a][b][length] is not None:
            return memo[a][b][length]
        piece1 = s1[a:a + length]
        piece2 = s2[b:b + length]
        match = piece1 == piece2
        # Pieces with different letters can never match, so only cut when the letters agree.
        if not match and sorted(piece1) == sorted(piece2):
            fits = False
            for cut in range(1, length):
                rest = length - cut
                # Kept in order: s1's first part must sit at the front of s2's piece.
                first, second = b, b + cut
                first_fits = same(a, first, cut)
                second_fits = first_fits and same(a + cut, second, rest)
                fits = first_fits and second_fits
                if not fits:
                    # Swapped: it must sit at the end, behind the other part.
                    first, second = b + rest, b
                    first_fits = same(a, first, cut)
                    second_fits = first_fits and same(a + cut, second, rest)
                    fits = first_fits and second_fits
                if fits:
                    break
            match = fits
        memo[a][b][length] = match
        return match

    return same(0, 0, n)
