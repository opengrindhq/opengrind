def word_pattern_match(pattern: str, s: str) -> bool:
    to_piece = {}

    def go(p, pos):
        if p == len(pattern):
            return pos == len(s)
        ch = pattern[p]
        if ch in to_piece:
            piece = to_piece[ch]
            return s.startswith(piece, pos) and go(p + 1, pos + len(piece))
        for end in range(pos + 1, len(s) + 1):
            to_piece[ch] = s[pos:end]
            if go(p + 1, end):
                return True
            del to_piece[ch]
        return False

    return go(0, 0)
