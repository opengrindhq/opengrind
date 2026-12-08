def daily_temperatures(temperatures):
    # Wrong on purpose: an equal reading settles a waiting day as if it were warmer.
    n = len(temperatures)
    answer = [0] * n
    stack = []
    for i, t in enumerate(temperatures):
        while stack and temperatures[stack[-1]] <= t:
            j = stack.pop()
            answer[j] = i - j
        stack.append(i)
    return answer
