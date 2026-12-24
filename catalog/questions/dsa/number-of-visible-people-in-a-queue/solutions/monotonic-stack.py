def can_see_persons_count(heights):
    n = len(heights)
    answer = [0] * n
    stack = []  # heights that can still be seen from further left; the shortest is on top
    for i in range(n - 1, -1, -1):
        height = heights[i]
        seen = 0
        while stack and stack[-1] < height:
            popped = stack.pop()  # seen from here, and hidden behind this person from now on
            seen += 1
        if stack:
            taller = stack[-1]  # the first taller person is seen too, and hides everyone after them
            seen += 1
        answer[i] = seen
        stack.append(height)
    return answer
