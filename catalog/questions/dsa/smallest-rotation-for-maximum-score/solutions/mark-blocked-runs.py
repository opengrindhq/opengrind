def best_rotation(nums: list[int]) -> int:
    n = len(nums)
    # marks[k] is how the number of blocked entries changes from rotation k - 1 to rotation k.
    # marks[n] is a spare box for runs that end at the last rotation. It is never read.
    marks = [0] * (n + 1)
    for i, value in enumerate(nums):
        if value == 0:
            continue
        # The blocked rotations are the `value` rotations that end at i, counted around the circle.
        start = (i - value + 1) % n
        after = i + 1
        if start <= i:
            marks[start] += 1
            marks[after] -= 1
        else:
            # The run wraps: one piece from start to the last rotation, one from 0 to i.
            marks[start] += 1
            marks[n] -= 1
            marks[0] += 1
            marks[after] -= 1
    blocked, best_k, fewest = 0, 0, None
    for k in range(n):
        blocked += marks[k]
        # Only fewer replaces the best, so a tie keeps the smaller rotation.
        if fewest is None or blocked < fewest:
            best_k, fewest = k, blocked
    return best_k
