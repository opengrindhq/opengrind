def rotate(matrix):
    size = len(matrix)
    for layer in range(size // 2):
        last = size - 1 - layer
        for offset in range(last - layer):
            top = matrix[layer][layer + offset]
            matrix[layer][layer + offset] = matrix[last - offset][layer]
            matrix[last - offset][layer] = matrix[last][last - offset]
            matrix[last][last - offset] = matrix[layer + offset][last]
            matrix[layer + offset][last] = top
