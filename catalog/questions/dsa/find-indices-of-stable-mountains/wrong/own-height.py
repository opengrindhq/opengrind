def stable_mountains(height, threshold):
    # Wrong on purpose: checks each mountain's own height, not the height of the one in front of it.
    return [i for i in range(1, len(height)) if height[i] > threshold]
