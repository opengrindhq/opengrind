def without_empty_end(pieces: list[str]) -> list[str]:
    keep = len(pieces)
    while keep > 0 and pieces[keep - 1] == "":
        keep -= 1
    return pieces[:keep]


def valid_i_p_address(query_i_p: str) -> str:
    # Wrong on purpose: empty pieces at the end are thrown away, as some languages' split does.
    pieces = query_i_p.split(".")
    parts = without_empty_end(pieces)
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
    groups = without_empty_end(query_i_p.split(":"))
    if len(groups) == 8 and all(
        1 <= len(group) <= 4 and all(c in hex_digits for c in group)
        for group in groups
    ):
        return "IPv6"
    return "Neither"
