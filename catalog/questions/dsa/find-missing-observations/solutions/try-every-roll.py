def missing_rolls(rolls, mean, n):
    needed = mean * (len(rolls) + n) - sum(rolls)

    def fill(count, remaining):
        if count == 0:
            return [] if remaining == 0 else None
        for face in range(1, 7):
            rest = fill(count - 1, remaining - face)
            if rest is not None:
                return [face] + rest
        return None

    found = fill(n, needed)
    return found if found is not None else []
