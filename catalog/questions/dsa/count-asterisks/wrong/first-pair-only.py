def count_asterisks(s: str) -> int:
    # Wrong on purpose: only the first pair of bars is taken into account.
    first = s.find("|")
    if first == -1:
        return s.count("*")
    second = s.find("|", first + 1)
    inner = s[first + 1:second]
    return s.count("*") - inner.count("*")
