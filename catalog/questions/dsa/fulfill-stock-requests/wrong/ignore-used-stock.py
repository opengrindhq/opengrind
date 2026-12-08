def fulfill_requests(items, counts, requests):
    # Wrong on purpose: checks the stock but never uses it up.
    stock = dict(zip(items, counts))
    return [stock.get(name, 0) > 0 for name in requests]
