def count_black_blocks(m: int, n: int, coordinates: list[list[int]]) -> list[int]:
    # Only blocks next to a black cell can hold any; every other block holds zero.
    rows, cols = m - 1, n - 1  # a block's top-left corner fits in this many rows and columns
    touched: dict[int, int] = {}
    for x, y in coordinates:
        for cx in (x - 1, x):
            for cy in (y - 1, y):
                if 0 <= cx < rows and 0 <= cy < cols:
                    key = cx * n + cy
                    tally = touched.get(key, 0) + 1
                    touched[key] = tally

    arr = [0] * 5
    for count in touched.values():
        arr[count] += 1
    with_black = 0  # blocks that hold at least one black cell
    for held in range(1, 5):
        with_black += arr[held]
    arr[0] = rows * cols - with_black
    return arr
