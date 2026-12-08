def largest_rectangle_area(heights):
    # Wrong on purpose: never clears the stack after the last bar, so a rising run at the end is never measured.
    best = 0
    stack = []
    for i, h in enumerate(heights):
        start = i
        while stack and stack[-1][1] >= h:
            start, top = stack.pop()
            best = max(best, top * (i - start))
        stack.append((start, h))
    return best
