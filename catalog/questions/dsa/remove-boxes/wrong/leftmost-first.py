def remove_boxes(boxes):
    row = list(boxes)
    total = 0
    while row:
        k = 1
        while k < len(row) and row[k] == row[0]:
            k += 1
        total += k * k
        row = row[k:]
    return total
