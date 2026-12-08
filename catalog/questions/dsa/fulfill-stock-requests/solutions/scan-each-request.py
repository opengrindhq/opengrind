def fulfill_requests(items, counts, requests):
    stock = list(counts)
    result = []
    for name in requests:
        found = False
        for i in range(len(items)):
            if items[i] == name and stock[i] > 0:
                stock[i] -= 1
                found = True
                break
        result.append(found)
    return result
