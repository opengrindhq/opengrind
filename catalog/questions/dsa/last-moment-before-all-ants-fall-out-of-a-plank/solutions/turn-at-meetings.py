def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    ants = sorted([(x, -1) for x in left] + [(x, 1) for x in right])
    at = [x for x, _ in ants]  # where each ant is, from left to right
    way = [d for _, d in ants]  # -1 walks left, 1 walks right
    first, last = 0, len(at) - 1  # the ants still on the plank
    t = 0
    while True:
        if at[first] == 0 and way[first] == -1:
            at[first] = None  # it fell off the left end
            first += 1
        if at[last] == n and way[last] == 1:
            at[last] = None  # it fell off the right end
            last -= 1
        if first > last:
            return t
        # One second is two half steps: ants one apart meet halfway between two positions.
        for _ in range(2):
            for i in range(first, last + 1):
                at[i] += way[i] * 0.5
            for i in range(first, last):
                if at[i] == at[i + 1]:
                    way[i], way[i + 1] = -1, 1  # they met, so both turn around
        t += 1
