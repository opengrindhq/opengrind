def word_pattern_match(pattern: str, s: str) -> bool:
    to_piece = {}
    used = set()

    def go(p, pos):
        if p == len(pattern):
            return pos == len(s)
        ch = pattern[p]
        if ch in to_piece:
            piece = to_piece[ch]
            return s.startswith(piece, pos) and go(p + 1, pos + len(piece))
        for end in range(pos + 1, len(s) + 1):
            piece = s[pos:end]
            if piece in used:
                continue
            to_piece[ch] = piece
            used.add(piece)
            if go(p + 1, end):
                return True
            del to_piece[ch]
            used.discard(piece)
        return False

    return go(0, 0)
