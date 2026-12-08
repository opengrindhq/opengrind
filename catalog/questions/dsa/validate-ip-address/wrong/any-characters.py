def valid_i_p_address(query_i_p: str) -> str:
    ipv4_parts = query_i_p.split(".")
    if len(ipv4_parts) == 4 and all(
        1 <= len(part) <= 3
        and part.isdigit()
        and (part == "0" or part[0] != "0")
        and int(part) <= 255
        for part in ipv4_parts
    ):
        return "IPv4"
    # Wrong on purpose: IPv6 groups are only checked for their length, not for hex digits.
    ipv6_groups = query_i_p.split(":")
    if len(ipv6_groups) == 8 and all(1 <= len(group) <= 4 for group in ipv6_groups):
        return "IPv6"
    return "Neither"
