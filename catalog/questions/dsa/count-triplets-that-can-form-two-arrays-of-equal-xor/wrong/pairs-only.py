def count_triplets(arr: list[int]) -> int:
    # Wrong on purpose: counts each equal pair of prefix values once, forgetting that j can move between them.
    n = len(arr)
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    seen = {}
    answer = 0
    for m in range(n + 1):
        v = prefix[m]
        answer += seen.get(v, 0)
        seen[v] = seen.get(v, 0) + 1
    return answer
