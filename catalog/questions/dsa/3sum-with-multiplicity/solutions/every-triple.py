def three_sum_multi(arr: list[int], target: int) -> int:
    n = len(arr)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                added = arr[i] + arr[j] + arr[k]
                if added == target:
                    total += 1
    return total % (10**9 + 7)
