def loyal_customers(first_customers: list[int], first_pages: list[int], second_customers: list[int], second_pages: list[int]) -> list[int]:
    # Wrong on purpose: counts views instead of distinct pages.
    views = {}
    for customer in first_customers + second_customers:
        views[customer] = views.get(customer, 0) + 1
    in_both = set(first_customers) & set(second_customers)
    return [customer for customer in in_both if views[customer] >= 2]
