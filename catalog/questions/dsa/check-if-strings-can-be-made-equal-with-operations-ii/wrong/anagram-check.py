def check_strings(s1: str, s2: str) -> bool:
    # Wrong on purpose: treats any rearrangement of the letters as reachable.
    return sorted(s1) == sorted(s2)
