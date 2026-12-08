def max_operations(s: str) -> int:
    cells = list(s)
    n = len(cells)
    count = 0
    while True:
        start = next((i for i in range(n - 1) if cells[i] == "1" and cells[i + 1] == "0"), None)
        if start is None:
            return count
        end = start + 1
        while end < n and cells[end] == "0":
            end += 1
        # The one stops just before the next one, or at the last position.
        cells[start] = "0"
        cells[end - 1] = "1"
        count += 1
