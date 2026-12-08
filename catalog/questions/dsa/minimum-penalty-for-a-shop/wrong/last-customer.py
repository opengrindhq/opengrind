def best_closing_time(customers):
    # Wrong on purpose: always closes right after the last customer.
    return customers.rfind("Y") + 1
