def loyal_customers(first_customers: list[int], first_pages: list[int], second_customers: list[int], second_pages: list[int]) -> list[int]:
    first = {}
    second = {}
    for customer, page in zip(first_customers, first_pages):
        first.setdefault(customer, set()).add(page)
    for customer, page in zip(second_customers, second_pages):
        second.setdefault(customer, set()).add(page)
    result = []
    for customer in first:
        if customer not in second:
            continue
        # A page viewed on both days is in the joined set once.
        together = first[customer] | second[customer]
        if len(together) >= 2:
            result.append(customer)
    return result
