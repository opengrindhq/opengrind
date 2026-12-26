def find_city(ranges: list[list[str]], ip: str) -> str:
    def to_number(address: str) -> int:
        parts = address.split(".")
        value = 0
        for part in parts:
            value = value * 256 + int(part)
        return value

    rows = sorted((to_number(start), to_number(end), city) for start, end, city in ranges)
    target = to_number(ip)
    # Find the last range that starts at or before the target.
    low, high = 0, len(rows) - 1
    found = -1
    while low <= high:
        mid = (low + high) // 2
        if rows[mid][0] <= target:
            found = mid
            low = mid + 1
        else:
            high = mid - 1
    if found >= 0 and target <= rows[found][1]:
        return rows[found][2]
    return ""
