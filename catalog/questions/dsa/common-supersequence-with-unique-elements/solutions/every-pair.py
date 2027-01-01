def has_common_supersequence(arr1: list[int], arr2: list[int]) -> bool:
    pos = {v: i for i, v in enumerate(arr2)}
    for i in range(len(arr1)):
        a = arr1[i]
        pa = pos.get(a, -1)
        if pa < 0:
            continue  # arr2 says nothing about a number it doesn't hold
        for j in range(i + 1, len(arr1)):
            b = arr1[j]
            pb = pos.get(b, -1)
            # a comes before b in arr1, so it must in arr2 too.
            if pb >= 0 and pb < pa:
                return False
    return True
