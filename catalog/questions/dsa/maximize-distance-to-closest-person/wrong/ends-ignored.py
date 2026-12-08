def max_dist_to_closest(seats: list[int]) -> int:
    # Wrong on purpose: only looks at the gaps between two people, forgetting the empty runs at either end.
    people = [i for i, seat in enumerate(seats) if seat == 1]
    best = 0
    for previous, current in zip(people, people[1:]):
        best = max(best, (current - previous) // 2)
    return best
