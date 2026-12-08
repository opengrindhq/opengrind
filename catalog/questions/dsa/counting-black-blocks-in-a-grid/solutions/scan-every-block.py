def count_black_blocks(m: int, n: int, coordinates: list[list[int]]) -> list[int]:
    # Looks at every block in the grid, one at a time.
    black = set((x, y) for x, y in coordinates)
    arr = [0] * 5
    for x in range(m - 1):
        for y in range(n - 1):
            count = ((x, y) in black) + ((x + 1, y) in black) + ((x, y + 1) in black) + ((x + 1, y + 1) in black)
            arr[count] += 1
    return arr
