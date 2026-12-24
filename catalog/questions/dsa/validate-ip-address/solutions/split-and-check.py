def valid_i_p_address(query_i_p: str) -> str:
    # Splitting keeps empty parts, so a trailing separator still counts as a part.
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

    hex_digits = "0123456789abcdefABCDEF"
    groups = query_i_p.split(":")
    if len(groups) == 8:
        valid = True
        for group in groups:
            length_ok = 1 <= len(group) <= 4
            all_hex = all(c in hex_digits for c in group)
            if not (length_ok and all_hex):
                valid = False
                break
        if valid:
            return "IPv6"
    return "Neither"
