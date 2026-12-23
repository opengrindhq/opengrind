def daily_temperatures(temperatures):
    n = len(temperatures)
    answer = [0] * n
    stack = []  # days still waiting for a warmer day; the coldest is on top
    for i, t in enumerate(temperatures):
        while stack and temperatures[stack[-1]] < t:
            j = stack.pop()
            wait = i - j
            answer[j] = wait
        stack.append(i)
    return answer
