def max_shipments(weight: list[int]) -> int:
    stack = []  # positions that can still be the nearest heavier one; the lightest is on top
    last_end = -1  # where the last taken shipment ends
    count = 0
    for r in range(len(weight)):
        w = weight[r]
        while stack and weight[stack[-1]] <= w:
            stack.pop()
        start = stack[-1] if stack else -1  # the nearest heavier position before r
        if start > last_end:
            count += 1
            last_end = r
        stack.append(r)
    return count
