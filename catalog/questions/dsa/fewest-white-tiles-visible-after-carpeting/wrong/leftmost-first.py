def minimum_white_tiles(floor: str, num_carpets: int, carpet_len: int) -> int:
    # Wrong on purpose: each carpet starts on the first white tile that is still showing.
    n = len(floor)
    covered = [False] * n
    placed = 0
    for i in range(n):
        if placed == num_carpets:
            break
        if floor[i] == "1" and not covered[i]:
            placed += 1
            for j in range(i, min(n, i + carpet_len)):
                covered[j] = True
    return sum(1 for i in range(n) if floor[i] == "1" and not covered[i])
