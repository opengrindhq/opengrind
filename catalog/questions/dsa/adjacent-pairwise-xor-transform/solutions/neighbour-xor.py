def pairwise_xor_transform(arr: list[int]) -> list[int]:
    out = [arr[i] ^ arr[i + 1] for i in range(len(arr) - 1)]
    out.append(arr[-1])
    return out
