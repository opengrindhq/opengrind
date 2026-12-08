def count_pairs(coordinates, k):
    total = 0
    for i in range(len(coordinates)):
        x1, y1 = coordinates[i]
        for j in range(i + 1, len(coordinates)):
            x2, y2 = coordinates[j]
            if (x1 ^ x2) + (y1 ^ y2) == k:
                total += 1
    return total
