def count_triplets(arr: list[int]) -> int:
    n = len(arr)
    # prefix[m] is the XOR of the first m values, so any part's XOR is two of them XORed together.
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            for k in range(j, n):
                end = k + 1  # the cut after the second part
                a = prefix[j] ^ prefix[i]
                b = prefix[end] ^ prefix[j]
                if a == b:
                    total += 1
    return total
