def partition(s):
    result = []
    current = []  # the pieces taken so far, shared by every call

    def walk(start):
        if start == len(s):
            cut = list(current)  # a copy: current keeps changing
            result.append(cut)
            return
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            mirrored = piece[::-1]
            if piece == mirrored:
                current.append(piece)
                walk(end)
                current.pop()

    walk(0)
    return result
