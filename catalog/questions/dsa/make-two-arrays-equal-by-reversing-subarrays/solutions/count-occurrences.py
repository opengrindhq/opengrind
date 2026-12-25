def can_be_equal(target, arr):
    balance = {}
    for value in target:
        count = balance.get(value, 0) + 1
        balance[value] = count
    for value in arr:
        count = balance.get(value, 0) - 1
        balance[value] = count
    return all(count == 0 for count in balance.values())
