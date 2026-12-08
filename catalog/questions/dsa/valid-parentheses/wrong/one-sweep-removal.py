def is_valid(s: str) -> bool:
    # Wrong on purpose: removes each kind of pair once, with no repeat.
    return s.replace("()", "").replace("[]", "").replace("{}", "") == ""
