def count_pairs(coordinates, k):
    total = 0
    for i in range(len(coordinates) - 1):
        x1, y1 = coordinates[i]
        for j in range(i + 1, len(coordinates)):
            x2, y2 = coordinates[j]
            x_part = x1 ^ x2
            y_part = y1 ^ y2
            distance = x_part + y_part
            if distance == k:
                total += 1
    return total
