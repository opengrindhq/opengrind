def remove_boxes(boxes):
    def best_from(row):
        # The highest score for a row that still stands.
        if not row:
            return 0
        best = 0
        for i in range(len(row)):
            for j in range(i, len(row)):
                if row[j] != row[i]:
                    break
                block = row[i:j + 1]
                score = len(block) * len(block)
                rest = best_from(row[:i] + row[j + 1:])
                best = max(best, score + rest)
        most = best
        return most

    return best_from(list(boxes))
