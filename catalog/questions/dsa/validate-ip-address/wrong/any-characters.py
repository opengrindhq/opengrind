def valid_i_p_address(query_i_p: str) -> str:
    parts = query_i_p.split(".")
    if len(parts) == 4:
        valid = True
        for part in parts:
            is_number = 1 <= len(part) <= 3 and part.isdigit()
            no_extra_zero = part == "0" or not part.startswith("0")
            in_range = is_number and int(part) <= 255
            if not (is_number and no_extra_zero and in_range):
                valid = False
                break
        if valid:
            return "IPv4"

    # Wrong on purpose: IPv6 groups are only checked for their length, not for hex digits.
    groups = query_i_p.split(":")
    lengths = [len(group) for group in groups]
    if len(groups) == 8:
        valid = True
        for length in lengths:
            if not 1 <= length <= 4:
                valid = False
                break
        if valid:
            return "IPv6"
    return "Neither"
