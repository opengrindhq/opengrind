def valid_arrangement(pairs: list[list[int]]) -> list[list[int]]:
    used = [False] * len(pairs)
    arrangement: list[list[int]] = []

    def extend(end):
        if len(arrangement) == len(pairs):
            return True
        for i, (start, finish) in enumerate(pairs):
            if used[i] or (arrangement and start != end):
                continue
            used[i] = True
            arrangement.append([start, finish])
            if extend(finish):
                return True
            arrangement.pop()
            used[i] = False
        return False

    extend(None)
    return arrangement
