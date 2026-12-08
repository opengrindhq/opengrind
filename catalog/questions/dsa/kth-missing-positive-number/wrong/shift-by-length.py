def find_kth_positive(arr: list[int], k: int) -> int:
    # Wrong on purpose: treats every listed number as one that sits below the answer.
    return k + len(arr)
