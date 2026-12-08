def eaten_apples(apples, days):
    # Eats from the newest batch first; a rotten batch is dropped once it reaches the top.
    stack = []  # [rot day, apples left], newest on top
    eaten = 0
    day = 0
    n = len(apples)
    while day < n or stack:
        if day < n and apples[day] > 0:
            stack.append([day + days[day], apples[day]])
        while stack and stack[-1][0] <= day:
            stack.pop()
        if stack:
            stack[-1][1] -= 1
            eaten += 1
            if stack[-1][1] == 0:
                stack.pop()
        day += 1
    return eaten
