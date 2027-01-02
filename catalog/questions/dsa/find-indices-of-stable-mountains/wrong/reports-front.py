def stable_mountains(height, threshold):
    # Wrong on purpose: collects the tall mountain itself, not the one behind it.
    return [i - 1 for i in range(1, len(height)) if height[i - 1] > threshold]
