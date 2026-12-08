def count_triplets(arr: list[int]) -> int:
    # Wrong on purpose: pairs each position only with the nearest earlier position that has the same prefix value.
    n = len(arr)
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    last = {}
    answer = 0
    for m in range(n + 1):
        v = prefix[m]
        if v in last:
            answer += m - 1 - last[v]
        last[v] = m
    return answer
