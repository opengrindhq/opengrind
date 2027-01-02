def loyal_customers(first_customers: list[int], first_pages: list[int], second_customers: list[int], second_pages: list[int]) -> list[int]:
    result = []
    for customer in set(first_customers):
        pages = set()
        on_day_two = False
        for i in range(len(first_customers)):
            if first_customers[i] == customer:
                pages.add(first_pages[i])
        for i in range(len(second_customers)):
            if second_customers[i] == customer:
                pages.add(second_pages[i])
                on_day_two = True
        if on_day_two and len(pages) >= 2:
            result.append(customer)
    return result
