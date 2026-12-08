def depth_sum(items):
    def total(xs, d):
        return sum(x.get_integer() * d if x.is_integer() else total(x.get_list(), d + 1) for x in xs)
    return total(items, 1)
