def longest_subsequence(arr: list[int], difference: int) -> int:
    # best_ending_at[i] is the longest chain that ends at position i.
    best_ending_at = []
    for i in range(len(arr)):
        wanted = arr[i] - difference
        before = 0
        for j in range(i):
            if arr[j] == wanted:
                before = max(before, best_ending_at[j])
        best_ending_at.append(before + 1)
    return max(best_ending_at)
