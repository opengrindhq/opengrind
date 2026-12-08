def count_matches(items: list[list[str]], rule_key: str, rule_value: str) -> int:
    # Wrong on purpose: counts an item when the value appears in any field, ignoring the rule key.
    return sum(1 for item in items if rule_value in item)
