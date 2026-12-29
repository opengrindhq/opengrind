def max_delete_operations(s):
    def most_from(left):
        best = 1  # delete everything that is left
        for size in range(1, len(left) // 2 + 1):
            block = left[:size]
            if block == left[size:2 * size]:
                rest = left[size:]
                after = most_from(rest)
                best = max(best, 1 + after)
        return best

    most = most_from(s)
    return most
