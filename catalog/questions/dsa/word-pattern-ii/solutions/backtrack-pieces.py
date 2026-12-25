def word_pattern_match(pattern: str, s: str) -> bool:
    to_piece = {}
    used = set()

    def go(p, pos):
        if p == len(pattern):
            done = pos == len(s)
            return done
        ch = pattern[p]
        if ch in to_piece:
            piece = to_piece[ch]
            end = pos + len(piece)
            allowed = s.startswith(piece, pos)
            return allowed and go(p + 1, end)
        for end in range(pos + 1, len(s) + 1):
            piece = s[pos:end]
            allowed = piece not in used
            if not allowed:
                continue
            to_piece[ch] = piece
            used.add(piece)
            if go(p + 1, end):
                return True
            del to_piece[ch]
            used.discard(piece)
        return False

    return go(0, 0)
