def pairwise_xor_transform(arr: list[int]) -> list[int]:
    n = len(arr)
    out = []
    for i in range(n - 1):
        j = i + 1
        value = arr[i] ^ arr[j]
        out.append(value)
    out.append(arr[n - 1])
    return out
