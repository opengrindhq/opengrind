def rearrange_alternate(arr: list[int]) -> list[int]:
    low, high = 0, len(arr) - 1
    out = []
    take_high = True
    while low <= high:
        if take_high:
            out.append(arr[high])
            high -= 1
        else:
            out.append(arr[low])
            low += 1
        take_high = not take_high
    return out
