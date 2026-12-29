def divide_chocolates(arr: list[int], k: int) -> int:
    # Wrong on purpose: assumes the total can always be shared evenly.
    return sum(arr) // (k + 1)
