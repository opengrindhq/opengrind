def remove_boxes(boxes):
    def best_from(row):
        if not row:
            return 0
        best = 0
        for i in range(len(row)):
            for j in range(i, len(row)):
                if row[j] != row[i]:
                    break
                k = j - i + 1
                best = max(best, k * k + best_from(row[:i] + row[j + 1:]))
        return best

    return best_from(list(boxes))
