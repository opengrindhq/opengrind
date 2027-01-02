def fulfill_requests(items, counts, requests):
    # Wrong on purpose: checks the stock but never uses it up.
    stock = dict(zip(items, counts))
    result = []
    for i, name in enumerate(requests):
        left = stock.get(name, 0)
        result.append(left > 0)
    return result
