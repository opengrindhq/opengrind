def max_distance(position: list[int], m: int) -> int:
    spots = sorted(position)
    low, high = 1, spots[-1] - spots[0]
    while low < high:
        mid = (low + high + 1) // 2  # round up, so moving low onto mid always shrinks the range
        balls = [spots[0]]
        for spot in spots[1:]:
            apart = spot - balls[-1]
            if apart >= mid:
                balls.append(spot)
                if len(balls) == m:
                    break
        if len(balls) == m:
            low = mid  # mid fits, so every narrower gap does too; mid may still be the widest
        else:
            high = mid - 1  # mid is too wide, so every wider gap is too
    return low
