def max_dist_to_closest(seats: list[int]) -> int:
    people = [i for i, seat in enumerate(seats) if seat == 1]
    # The empty run before the first person and the empty run after the last one each have one person nearby.
    best = max(people[0], len(seats) - 1 - people[-1])
    # Between two neighbouring people, the best seat is halfway between them.
    for previous, current in zip(people, people[1:]):
        best = max(best, (current - previous) // 2)
    return best
