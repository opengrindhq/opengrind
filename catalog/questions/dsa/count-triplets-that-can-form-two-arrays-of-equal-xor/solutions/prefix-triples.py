def count_triplets(arr: list[int]) -> int:
    n = len(arr)
    # prefix[m] is the XOR of the first m values, so any segment's XOR is two prefix values XORed together.
    prefix = [0] * (n + 1)
    for m in range(n):
        prefix[m + 1] = prefix[m] ^ arr[m]
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j, n):
                a = prefix[j] ^ prefix[i]
                b = prefix[k + 1] ^ prefix[j]
                if a == b:
                    total += 1
    return total
