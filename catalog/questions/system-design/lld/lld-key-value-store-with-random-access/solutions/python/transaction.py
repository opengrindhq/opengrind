from whole import WholeNumber


class Transaction:
    """Works on copies of the fields it touches, and puts them in the store only if every step worked."""

    def __init__(self, store):
        self.store = store
        self.copies = {}

    def run(self, ops):
        if not ops:
            return False
        for op in ops:
            if not self._step(op):
                return False
        self._commit()
        return True

    def _step(self, op):
        if len(op) == 5 and op[0] == "write":
            position = WholeNumber.parse(op[3], True)
            field = None if position is None else self._target(op[1], op[2])
            return field is not None and field.write(position, op[4])
        if len(op) == 4 and op[0] == "increment":
            delta = WholeNumber.parse(op[3], True)
            field = None if delta is None else self._target(op[1], op[2])
            return field is not None and field.increment(delta) >= 0
        return False

    def _target(self, key, name):
        of_key = self.copies.setdefault(key, {})
        copy = of_key.get(name)
        if copy is None:
            original = self.store.field(key, name)
            if original is None:
                return None
            copy = original.copy()
            of_key[name] = copy
        return copy

    def _commit(self):
        for key, of_key in self.copies.items():
            for name, copy in of_key.items():
                self.store.replace(key, name, copy)
