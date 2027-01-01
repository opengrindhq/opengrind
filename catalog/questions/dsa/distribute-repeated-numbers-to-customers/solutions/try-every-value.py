from collections import Counter


def can_distribute(nums, quantity):
    stock = dict(Counter(nums))  # copies left of each value
    orders = sorted(quantity, reverse=True)

    def place(i):
        if i == len(orders):
            return True
        tried = set()
        for value, have in stock.items():
            # Values with the same copies left are interchangeable: try each count once.
            if have >= orders[i] and have not in tried:
                tried.add(have)
                stock[value] -= orders[i]
                if place(i + 1):
                    return True
                stock[value] += orders[i]
        return False

    return place(0)
