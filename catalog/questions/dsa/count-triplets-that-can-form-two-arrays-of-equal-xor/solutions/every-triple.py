def count_triplets(arr: list[int]) -> int:
    n = len(arr)
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            for k in range(j, n):
                a = 0  # XOR of the first part, i to j - 1
                for t in range(i, j):
                    a ^= arr[t]
                b = 0  # XOR of the second part, j to k
                for t in range(j, k + 1):
                    b ^= arr[t]
                if a == b:
                    total += 1
    return total
