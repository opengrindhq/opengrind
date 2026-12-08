def rearrange_alternate(arr: list[int]) -> list[int]:
    # Wrong on purpose: copies one largest and one smallest per round for len // 2 rounds, so the middle value of an odd list is dropped.
    low, high = 0, len(arr) - 1
    out = []
    for _ in range(len(arr) // 2):
        out.append(arr[high])
        out.append(arr[low])
        high -= 1
        low += 1
    return out
