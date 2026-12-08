def fulfill_requests(items, counts, requests):
    stock = {}
    for name, count in zip(items, counts):
        stock[name] = count
    result = []
    for name in requests:
        left = stock.get(name, 0)
        if left > 0:
            stock[name] = left - 1
            result.append(True)
        else:
            result.append(False)
    return result
