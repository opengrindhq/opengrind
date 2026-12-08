def can_cross(stones):
    # Wrong on purpose: from each stone, takes the longest allowed jump that lands on a stone, and never backtracks.
    stone_set = set(stones)
    position, last = stones[0], 0
    while position != stones[-1]:
        for step in (last + 1, last, last - 1):
            if step > 0 and position + step in stone_set:
                position, last = position + step, step
                break
        else:
            return False
    return True
