def can_be_equal(target, arr):
    balance = {}
    for value in target:
        balance[value] = balance.get(value, 0) + 1
    for value in arr:
        balance[value] = balance.get(value, 0) - 1
    return all(count == 0 for count in balance.values())
