from collections import Counter


def can_distribute(nums, quantity):
    stock = list(Counter(nums).values())
    orders = sorted(quantity, reverse=True)

    def place(i):
        if i == len(orders):
            return True
        tried = set()
        for k, have in enumerate(stock):
            # Values with the same copies left are interchangeable: try each count once.
            if have >= orders[i] and have not in tried:
                tried.add(have)
                stock[k] -= orders[i]
                if place(i + 1):
                    return True
                stock[k] += orders[i]
        return False

    return place(0)
