def longest_built_string(x, y, z):
    def most_pieces(aa, bb, ab, last):
        # The most pieces that can still be added after `last`, with these many of each kind left.
        left = aa + bb + ab
        if left == 0:
            # Every piece is used, so nothing can be added.
            return 0
        most = 0
        if last == "AA":
            # The string ends in A A, so only BB can follow.
            if bb > 0:
                most = 1 + most_pieces(aa, bb - 1, ab, "BB")
            return most
        # The string is empty or ends in B, so AA and AB both fit.
        if aa > 0:
            most = max(most, 1 + most_pieces(aa - 1, bb, ab, "AA"))
        if ab > 0:
            most = max(most, 1 + most_pieces(aa, bb, ab - 1, "AB"))
        # BB fits here only as the very first piece.
        if last == "" and bb > 0:
            most = max(most, 1 + most_pieces(aa, bb - 1, ab, "BB"))
        return most

    return 2 * most_pieces(x, y, z, "")
