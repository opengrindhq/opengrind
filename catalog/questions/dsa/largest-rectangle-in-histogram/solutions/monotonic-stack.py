def largest_rectangle_area(heights):
    bars = heights + [0]  # the extra zero-height bar empties the stack
    best = 0
    stack = []  # (start, height) of rectangles still open; heights rise from bottom to top
    for i, h in enumerate(bars):
        start = i
        while stack and stack[-1][1] >= h:
            start, height = stack.pop()
            width = i - start
            area = height * width
            best = max(best, area)
        stack.append((start, h))  # h fits as far back as the last rectangle it closed
    return best
