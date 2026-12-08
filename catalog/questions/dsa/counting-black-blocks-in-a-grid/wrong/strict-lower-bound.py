def count_black_blocks(m: int, n: int, coordinates: list[list[int]]) -> list[int]:
    # Wrong on purpose: the lower bound is strict, so blocks whose top-left corner is in row 0 or column 0 are never counted.
    touched: dict[int, int] = {}
    for x, y in coordinates:
        for cx in (x - 1, x):
            for cy in (y - 1, y):
                if 0 < cx < m - 1 and 0 < cy < n - 1:
                    key = cx * n + cy
                    touched[key] = touched.get(key, 0) + 1

    arr = [0] * 5
    for count in touched.values():
        arr[count] += 1
    arr[0] = (m - 1) * (n - 1) - sum(arr[1:])
    return arr
