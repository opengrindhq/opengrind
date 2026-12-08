def count_triplets(arr: list[int]) -> int:
    n = len(arr)
    # prefix[m] is the XOR of the first m values. Two segments with equal XOR
    # exactly when prefix[i] == prefix[k + 1].
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    count = {}      # how many positions so far have each prefix value
    index_sum = {}  # the sum of those positions
    answer = 0
    for m in range(n + 1):
        v = prefix[m]
        if v in count:
            # Each earlier position i with this value pairs with m; j can be any of the m - i - 1 positions between.
            answer += count[v] * (m - 1) - index_sum[v]
        count[v] = count.get(v, 0) + 1
        index_sum[v] = index_sum.get(v, 0) + m
    return answer
