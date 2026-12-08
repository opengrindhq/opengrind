def daily_temperatures(temperatures):
    # Wrong on purpose: only tomorrow is checked.
    n = len(temperatures)
    answer = [0] * n
    for i in range(n - 1):
        if temperatures[i + 1] > temperatures[i]:
            answer[i] = 1
    return answer
