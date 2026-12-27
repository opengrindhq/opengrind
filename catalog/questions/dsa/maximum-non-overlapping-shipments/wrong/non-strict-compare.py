def max_shipments(weight: list[int]) -> int:
    # Wrong on purpose: equal weights count as heavier, so a run of equal entries can form a valid piece.
    stack = []
    last_end = -1
    count = 0
    for r in range(len(weight)):
        w = weight[r]
        while stack and weight[stack[-1]] < w:
            stack.pop()
        start = stack[-1] if stack else -1
        if start > last_end:
            count += 1
            last_end = r
        stack.append(r)
    return count
