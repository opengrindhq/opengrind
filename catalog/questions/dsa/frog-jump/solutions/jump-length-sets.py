def can_cross(stones):
    index = {position: i for i, position in enumerate(stones)}
    # reach[i] holds the lengths of the last jump with which the frog can land on stone i.
    # The first stone counts as a jump of 0, so the only first jump allowed is 1.
    reach = [set() for _ in stones]
    reach[0].add(0)
    for i, position in enumerate(stones):
        for last in reach[i]:
            shorter, longer = last - 1, last + 1
            for step in (shorter, last, longer):
                landing = position + step
                if step > 0 and landing in index:
                    j = index[landing]
                    reach[j].add(step)
    return len(reach[-1]) > 0
