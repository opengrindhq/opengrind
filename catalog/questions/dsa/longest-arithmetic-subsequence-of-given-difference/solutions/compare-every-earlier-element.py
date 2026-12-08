def longest_subsequence(arr: list[int], difference: int) -> int:
    n = len(arr)
    best_ending_at = [1] * n
    for i in range(n):
        for j in range(i):
            if arr[i] - arr[j] == difference:
                best_ending_at[i] = max(best_ending_at[i], best_ending_at[j] + 1)
    return max(best_ending_at)
