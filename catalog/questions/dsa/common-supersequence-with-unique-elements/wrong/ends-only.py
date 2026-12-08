def has_common_supersequence(arr1: list[int], arr2: list[int]) -> bool:
    # Wrong on purpose: only the first and last shared numbers are compared.
    pos2 = {v: i for i, v in enumerate(arr2)}
    common = [v for v in arr1 if v in pos2]
    if len(common) < 2:
        return True
    return pos2[common[0]] < pos2[common[-1]]
