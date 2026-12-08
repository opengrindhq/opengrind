def can_cross(stones):
    index = {position: i for i, position in enumerate(stones)}
    last_index = len(stones) - 1
    # Each state is (index of the stone the frog is on, length of its last jump).
    stack = [(0, 0)]
    while stack:
        i, last = stack.pop()
        if i == last_index:
            return True
        for step in (last - 1, last, last + 1):
            if step > 0 and stones[i] + step in index:
                stack.append((index[stones[i] + step], step))
    return False
