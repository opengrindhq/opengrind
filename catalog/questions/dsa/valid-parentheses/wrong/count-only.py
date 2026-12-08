def is_valid(s: str) -> bool:
    # Wrong on purpose: compares only how many of each bracket there are.
    return s.count("(") == s.count(")") and s.count("[") == s.count("]") and s.count("{") == s.count("}")
