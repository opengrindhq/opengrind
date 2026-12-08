def remove_boxes(boxes):
    row = list(boxes)
    total = 0
    while row:
        best_start, best_len = 0, 0
        i = 0
        while i < len(row):
            j = i
            while j + 1 < len(row) and row[j + 1] == row[i]:
                j += 1
            if j - i + 1 > best_len:
                best_start, best_len = i, j - i + 1
            i = j + 1
        total += best_len * best_len
        row = row[:best_start] + row[best_start + best_len:]
    return total
