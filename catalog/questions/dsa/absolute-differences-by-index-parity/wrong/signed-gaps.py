def index_parity_gaps(arr: list[int]) -> list[int]:
    # Wrong on purpose: subtracts instead of taking the absolute difference, so the running value can go negative.
    running = [0, 0]
    seen = [False, False]
    for i, value in enumerate(arr):
        p = i % 2
        if not seen[p]:
            running[p] = value
            seen[p] = True
        else:
            running[p] = running[p] - value
    return running
