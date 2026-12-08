def check_record(s: str) -> bool:
    # Wrong on purpose: allows exactly two absences, where the rule needs fewer than two.
    return s.count("A") <= 2 and "LLL" not in s
