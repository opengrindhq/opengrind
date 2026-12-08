def max_dist_to_closest(seats: list[int]) -> int:
    # Wrong on purpose: counts the empty seats in each gap and halves that, one short when the gap has an odd number of empty seats.
    people = [i for i, seat in enumerate(seats) if seat == 1]
    best = max(people[0], len(seats) - 1 - people[-1])
    for previous, current in zip(people, people[1:]):
        best = max(best, (current - previous - 1) // 2)
    return best
