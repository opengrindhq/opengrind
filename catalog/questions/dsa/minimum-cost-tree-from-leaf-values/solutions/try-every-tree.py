def mct_from_leaf_values(arr):
    def best(i, j):
        if i == j:
            return 0
        answer = None
        for k in range(i, j):
            cost = best(i, k) + best(k + 1, j) + max(arr[i:k + 1]) * max(arr[k + 1:j + 1])
            if answer is None or cost < answer:
                answer = cost
        return answer

    return best(0, len(arr) - 1)
