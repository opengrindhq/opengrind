def is_possible(target):
    # Wrong on purpose: checks the largest entry once, without shrinking it again.
    if len(target) == 1:
        return target[0] == 1
    largest = max(target)
    rest = sum(target) - largest
    return largest > rest
