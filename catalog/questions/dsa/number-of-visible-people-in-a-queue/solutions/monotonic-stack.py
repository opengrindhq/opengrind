def can_see_persons_count(heights):
    n = len(heights)
    answer = [0] * n
    stack = []
    for i in range(n - 1, -1, -1):
        seen = 0
        while stack and stack[-1] < heights[i]:
            stack.pop()
            seen += 1
        if stack:
            seen += 1
        answer[i] = seen
        stack.append(heights[i])
    return answer
