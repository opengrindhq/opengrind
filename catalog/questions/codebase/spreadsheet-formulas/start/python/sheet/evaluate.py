"""Works out a formula's tree. Other cells are read through a function the sheet passes in."""
from . import addresses, values
from .parser import Binary, Call, Error, Negate, Number, Range, Ref


def evaluate(tree, read):
    """The value of tree. read(name) gives another cell's value: a float, an error, or None when it is empty."""
    if isinstance(tree, Number):
        return tree.value
    if isinstance(tree, Error):
        return tree.value
    if isinstance(tree, Ref):
        value = read(addresses.name(tree.column, tree.row))
        return 0.0 if value is None else value
    if isinstance(tree, Negate):
        value = evaluate(tree.operand, read)
        return value if values.is_error(value) else -value
    if isinstance(tree, Binary):
        left, right = evaluate(tree.left, read), evaluate(tree.right, read)
        error = values.first_error((left, right))
        return error if error is not None else _apply(tree.op, left, right)
    if isinstance(tree, Call):
        items = _arguments(tree.args, read)
        error = values.first_error(items)
        if error is not None:
            return error
        return _FUNCTIONS[tree.function](items)
    raise TypeError(f"not a formula tree: {tree!r}")


def _arguments(args, read):
    """Every value a function is given. Empty cells inside a range are left out."""
    items = []
    for arg in args:
        if isinstance(arg, Range):
            for name in addresses.cells_between(arg.first, arg.last):
                value = read(name)
                if value is not None:
                    items.append(value)
        else:
            items.append(evaluate(arg, read))
    return items


def _apply(op, left, right):
    if op == "+":
        return left + right
    if op == "-":
        return left - right
    if op == "*":
        return left * right
    try:
        return left // right
    except ZeroDivisionError:
        return values.DIV_ZERO


def _total(items):
    total = 0.0
    for item in items:
        total += item
    return total


_FUNCTIONS = {
    "SUM": _total,
    "MIN": lambda items: min(items) if items else 0.0,
    "MAX": lambda items: max(items) if items else 0.0,
}
