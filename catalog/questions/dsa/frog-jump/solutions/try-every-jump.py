def can_cross(stones):
    index = {position: i for i, position in enumerate(stones)}
    last_index = len(stones) - 1
    # Each state is (index of the stone the frog is on, length of its last jump).
    # The first stone counts as a jump of 0, so the only first jump allowed is 1.
    stack = [(0, 0)]
    while stack:
        i, last = stack.pop()
        if i == last_index:
            return True
        position = stones[i]
        shorter, longer = last - 1, last + 1
        for step in (shorter, last, longer):
            landing = position + step
            if step > 0 and landing in index:
                stack.append((index[landing], step))
    return False
