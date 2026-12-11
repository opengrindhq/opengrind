def find_city(ranges: list[list[str]], ip: str) -> str:
    def to_number(address: str) -> int:
        value = 0
        for part in address.split("."):
            value = value * 256 + int(part)
        return value

    target = to_number(ip)
    for start, end, city in ranges:
        # Wrong on purpose: treats the end address as outside the range.
        if to_number(start) <= target < to_number(end):
            return city
    return ""
