def kth_child_gender(n: int, k: int) -> bool:
    # Wrong on purpose: assumes the flag alternates by position alone.
    return k % 2 == 1
