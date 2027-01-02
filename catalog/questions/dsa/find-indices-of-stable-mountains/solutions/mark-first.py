def stable_mountains(height, threshold):
    tall = []
    for h in height:
        tall.append(h > threshold)
    stable = []
    for i in range(1, len(height)):
        front = i - 1
        if tall[front]:
            stable.append(i)
    return stable
