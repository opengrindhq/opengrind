def most_frequent_i_ds(nums, freq):
    size = 1 << 17  # IDs go up to 10^5, so 2^17 leaves are enough
    best = [0] * (2 * size)  # best[size + id] holds the count of that ID; each inner node holds the larger of its children
    count = [0] * size
    answer = []
    for x, f in zip(nums, freq):
        count[x] += f
        node = size + x
        best[node] = count[x]
        node //= 2
        while node:
            left, right = best[2 * node], best[2 * node + 1]
            best[node] = left if left > right else right
            node //= 2
        answer.append(best[1])
    return answer
