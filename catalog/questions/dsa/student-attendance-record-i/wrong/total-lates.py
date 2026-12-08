def check_record(s: str) -> bool:
    # Wrong on purpose: counts every late day in the record, not only runs of three in a row.
    return s.count("A") < 2 and s.count("L") < 3
