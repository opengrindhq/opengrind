def max_shipments(weight: list[int]) -> int:
    # Wrong on purpose: equal weights count as heavier, so a run of equal entries can form a valid piece.
    stack = []
    last_end = -1
    count = 0
    for r in range(len(weight)):
        while stack and weight[stack[-1]] < weight[r]:
            stack.pop()
        if stack and stack[-1] > last_end:
            count += 1
            last_end = r
        stack.append(r)
    return count
