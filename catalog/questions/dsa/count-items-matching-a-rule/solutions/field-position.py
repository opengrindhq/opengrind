def count_matches(items: list[list[str]], rule_key: str, rule_value: str) -> int:
    field = {"type": 0, "color": 1, "name": 2}[rule_key]
    return sum(1 for item in items if item[field] == rule_value)
