def can_cross(stones):
    # Wrong on purpose: the jump may stay the same or grow, but never shrink.
    index = {position: i for i, position in enumerate(stones)}
    reach = [set() for _ in stones]
    reach[0].add(0)
    for i, position in enumerate(stones):
        for last in reach[i]:
            for step in (last, last + 1):
                if step > 0 and position + step in index:
                    reach[index[position + step]].add(step)
    return len(reach[-1]) > 0
