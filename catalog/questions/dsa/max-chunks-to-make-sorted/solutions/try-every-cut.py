def max_chunks_to_sorted(arr: list[int]) -> int:
    n = len(arr)
    target = sorted(arr)
    best = 0
    # Each bit says whether to cut after that position.
    for cuts in range(1 << (n - 1)):
        pieces, start = [], 0
        for i in range(n - 1):
            if cuts >> i & 1:
                pieces.append(arr[start:i + 1])
                start = i + 1
        pieces.append(arr[start:])
        joined = []
        for piece in pieces:
            joined.extend(sorted(piece))
        if joined == target:
            best = max(best, len(pieces))
    return best
