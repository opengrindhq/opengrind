def three_sum_multi(arr: list[int], target: int) -> int:
    n = len(arr)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if arr[i] + arr[j] + arr[k] == target:
                    total += 1
    return total % (10**9 + 7)
