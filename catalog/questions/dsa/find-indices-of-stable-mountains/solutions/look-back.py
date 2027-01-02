def stable_mountains(height, threshold):
    stable = []
    for i in range(1, len(height)):
        front = i - 1
        if height[front] > threshold:
            stable.append(i)
    return stable
