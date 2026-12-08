def largest_rectangle_area(heights):
    best = 0
    stack = []  # (start index, height) of bars still open; heights increase from bottom to top
    for i, h in enumerate(heights + [0]):  # the extra zero-height bar empties the stack
        start = i
        while stack and stack[-1][1] >= h:
            start, top = stack.pop()
            best = max(best, top * (i - start))
        stack.append((start, h))
    return best
