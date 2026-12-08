def partition(s):
    # Wrong on purpose: a piece is accepted when its first and last letters match, without checking the middle.
    def walk(start):
        if start == len(s):
            return [[]]
        out = []
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece[0] == piece[-1]:
                out += [[piece] + rest for rest in walk(end)]
        return out

    return walk(0)
