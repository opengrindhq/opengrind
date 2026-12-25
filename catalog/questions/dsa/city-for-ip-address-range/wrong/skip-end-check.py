def find_city(ranges: list[list[str]], ip: str) -> str:
    def to_number(address: str) -> int:
        parts = address.split(".")
        value = 0
        for part in parts:
            value = value * 256 + int(part)
        return value

    rows = sorted((to_number(start), to_number(end), city) for start, end, city in ranges)
    target = to_number(ip)
    low, high = 0, len(rows) - 1
    found = -1
    while low <= high:
        mid = (low + high) // 2
        if rows[mid][0] <= target:
            found = mid
            low = mid + 1
        else:
            high = mid - 1
    # Wrong on purpose: returns the city of the last range starting at or before the address, never checking its end.
    return rows[found][2] if found >= 0 else ""
