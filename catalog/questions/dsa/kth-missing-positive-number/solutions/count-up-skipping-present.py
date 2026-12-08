def find_kth_positive(arr: list[int], k: int) -> int:
    present = set(arr)
    candidate, missing = 0, 0
    while True:
        candidate += 1
        if candidate not in present:
            missing += 1
            if missing == k:
                return candidate
