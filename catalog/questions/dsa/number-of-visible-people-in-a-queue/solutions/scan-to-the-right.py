def can_see_persons_count(heights):
    n = len(heights)
    answer = [0] * n
    for i in range(n):
        seen = 0
        tallest_between = 0
        for j in range(i + 1, n):
            viewer = heights[i]
            other = heights[j]
            shorter = min(viewer, other)
            visible = shorter > tallest_between  # everyone between must be shorter than both
            if visible:
                seen += 1
            tallest_between = max(tallest_between, other)
        answer[i] = seen
    return answer
