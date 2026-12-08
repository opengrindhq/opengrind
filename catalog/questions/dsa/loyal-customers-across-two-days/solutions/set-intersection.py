def loyal_customers(first_customers: list[int], first_pages: list[int], second_customers: list[int], second_pages: list[int]) -> list[int]:
    first = {}
    for c, p in zip(first_customers, first_pages):
        first.setdefault(c, set()).add(p)
    second = {}
    for c, p in zip(second_customers, second_pages):
        second.setdefault(c, set()).add(p)
    result = []
    for c in first:
        if c in second and len(first[c] | second[c]) >= 2:
            result.append(c)
    return result
