def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    n = len(arr)
    best = current = 0
    for i in range(n * k):
        copy = i // n
        place = i % n  # the same place in every copy
        grown = current + arr[place]
        current = max(0, grown)  # below zero: restart at the empty block
        best = max(best, current)
    return best % (10**9 + 7)
