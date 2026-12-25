def count_matches(items: list[list[str]], rule_key: str, rule_value: str) -> int:
    # Wrong on purpose: counts an item when the value appears in any field, ignoring the rule key.
    count = 0
    for item in items:
        if rule_value in item:
            count += 1
    return count
