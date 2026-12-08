def wrap(x):
    if x == 0:
        n = NestedInteger()
        n.set_integer(7)
        return n
    outer, inner = NestedInteger(), NestedInteger()
    inner.add(NestedInteger(x))
    outer.add(NestedInteger(x))
    outer.add(inner)
    return outer
