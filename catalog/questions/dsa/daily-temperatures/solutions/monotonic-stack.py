def daily_temperatures(temperatures):
    n = len(temperatures)
    answer = [0] * n
    stack = []  # days still waiting for a warmer day; the coldest waiting day is on top
    for i, t in enumerate(temperatures):
        while stack and temperatures[stack[-1]] < t:
            j = stack.pop()
            answer[j] = i - j
        stack.append(i)
    return answer
