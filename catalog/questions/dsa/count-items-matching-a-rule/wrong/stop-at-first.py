def count_matches(items: list[list[str]], rule_key: str, rule_value: str) -> int:
    # Wrong on purpose: returns as soon as one item matches.
    field = {"type": 0, "color": 1, "name": 2}[rule_key]
    for item in items:
        if item[field] == rule_value:
            return 1
    return 0
