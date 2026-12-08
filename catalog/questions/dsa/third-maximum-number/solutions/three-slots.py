def third_max(nums: list[int]) -> int:
    top = [None, None, None]
    for x in nums:
        if x in top:
            continue
        if top[0] is None or x > top[0]:
            top = [x, top[0], top[1]]
        elif top[1] is None or x > top[1]:
            top = [top[0], x, top[1]]
        elif top[2] is None or x > top[2]:
            top = [top[0], top[1], x]
    return top[0] if top[2] is None else top[2]
