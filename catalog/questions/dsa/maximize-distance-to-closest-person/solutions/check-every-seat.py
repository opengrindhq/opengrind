def max_dist_to_closest(seats: list[int]) -> int:
    n = len(seats)
    best = 0
    for i in range(n):
        if seats[i] == 1:
            continue
        person = -1  # the nearest person found so far
        for j in range(n):
            if seats[j] == 1 and (person == -1 or abs(i - j) < abs(i - person)):
                person = j
        nearest = abs(i - person)
        best = max(best, nearest)
    return best
