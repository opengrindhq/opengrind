def max_dist_to_closest(seats: list[int]) -> int:
    people = []
    for i, seat in enumerate(seats):
        if seat == 1:
            people.append(i)
    # Each end run has one person nearby, so its best seat is the one at the end of the row.
    before = people[0]
    after = len(seats) - 1 - people[-1]
    best = max(before, after)
    # Between two neighbouring people, the best seat is halfway.
    for previous, current in zip(people, people[1:]):
        gap = current - previous
        half = gap // 2
        best = max(best, half)
    return best
