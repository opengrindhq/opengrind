def find_city(ranges: list[list[str]], ip: str) -> str:
    def to_number(address: str) -> int:
        parts = address.split(".")
        value = 0
        for part in parts:
            value = value * 256 + int(part)
        return value

    target = to_number(ip)
    for start, end, city in ranges:
        start_number, end_number = to_number(start), to_number(end)
        if start_number <= target <= end_number:
            return city
    return ""
