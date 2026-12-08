def loyal_customers(first_customers: list[int], first_pages: list[int], second_customers: list[int], second_pages: list[int]) -> list[int]:
    # Wrong on purpose: counts views instead of distinct pages.
    in_first = set(first_customers)
    in_second = set(second_customers)
    views = {}
    for c in first_customers + second_customers:
        views[c] = views.get(c, 0) + 1
    return [c for c in in_first & in_second if views[c] >= 2]
