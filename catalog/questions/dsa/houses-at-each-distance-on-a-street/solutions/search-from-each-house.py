def count_pairs_by_distance(n: int, x: int, y: int) -> list[int]:
    streets = [[] for _ in range(n + 1)]
    for house in range(1, n):
        streets[house].append(house + 1)
        streets[house + 1].append(house)
    streets[x].append(y)
    streets[y].append(x)
    counts = [0] * n
    for start in range(1, n + 1):
        steps = [-1] * (n + 1)  # -1 means not reached yet
        steps[start] = 0
        line = [start]
        i = 0
        while i < len(line):
            here = line[i]
            i += 1
            for near in streets[here]:
                if steps[near] == -1:
                    steps[near] = steps[here] + 1
                    counts[steps[near] - 1] += 1
                    line.append(near)
    return counts
