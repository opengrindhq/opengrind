def check_valid_string(s: str) -> bool:
    # Wrong on purpose: compares the counts of each symbol and ignores their order.
    opens = s.count("(")
    closes = s.count(")")
    stars = s.count("*")
    return opens <= closes + stars and closes <= opens + stars
