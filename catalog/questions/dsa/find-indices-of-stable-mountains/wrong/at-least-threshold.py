def stable_mountains(height, threshold):
    # Wrong on purpose: a neighbour exactly equal to the threshold also counts as stable.
    return [i for i in range(1, len(height)) if height[i - 1] >= threshold]
