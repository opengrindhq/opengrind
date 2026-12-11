def find_city(ranges: list[list[str]], ip: str) -> str:
    # Wrong on purpose: compares the dotted strings as text.
    for start, end, city in ranges:
        if start <= ip <= end:
            return city
    return ""
