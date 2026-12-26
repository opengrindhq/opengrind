def count_triplets(arr: list[int]) -> int:
    n = len(arr)
    # prefix[m] is the XOR of the first m values, the running XOR at cut m.
    # Two parts have equal XOR exactly when prefix[i] == prefix[k + 1].
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    count = {}      # how many cuts so far have each running XOR
    index_sum = {}  # the sum of those cuts
    answer = 0
    for m in range(n + 1):
        v = prefix[m]
        starts = count.get(v, 0)
        start_sum = index_sum.get(v, 0)
        # A start at cut i leaves the middle cuts i + 1 to m - 1, which is last - i of them.
        last = m - 1
        added = starts * last - start_sum
        answer += added
        count[v] = starts + 1
        index_sum[v] = start_sum + m
    return answer
