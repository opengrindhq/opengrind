def longest_decomposition(text: str) -> int:
    def most_pieces(rest):
        if not rest:
            return 0
        best = 1  # keep the rest whole
        for size in range(1, len(rest) // 2 + 1):
            first = rest[:size]
            last = rest[-size:]
            if first == last:
                middle = rest[size:-size]
                inside = most_pieces(middle)
                pieces = inside + 2
                best = max(best, pieces)
        return best

    return most_pieces(text)
