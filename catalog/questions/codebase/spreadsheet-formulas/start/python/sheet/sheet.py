"""The sheet: what was typed into each cell, and what each cell shows."""
from . import addresses, values
from .evaluate import evaluate
from .parser import Error, Number, ParseError, parse


class Sheet:
    def __init__(self):
        self._entries = {}  # name -> the text as typed
        self._trees = {}    # name -> its parsed tree
        self._values = {}   # name -> its value, as of the last change

    def set(self, cell, text):
        """Types text into a cell. A formula starts with =; an empty text clears the cell."""
        name = cell.strip().upper()
        if addresses.parse(name) is None:
            return
        text = text.strip()
        if text:
            self._entries[name] = text
            self._trees[name] = read_entry(text)
        else:
            self._entries.pop(name, None)
            self._trees.pop(name, None)
        self._recalculate()

    def get(self, cell):
        """What the cell shows."""
        return values.show(self._values.get(cell.strip().upper()))

    def _recalculate(self):
        """Works out every cell again, each one after the cells it reads."""
        self._values = {}
        in_progress = set()

        def value_of(name):
            if name in self._values:
                return self._values[name]
            tree = self._trees.get(name)
            if tree is None:
                return None
            if name in in_progress:
                return values.CYCLE
            in_progress.add(name)
            value = evaluate(tree, value_of)
            in_progress.discard(name)
            self._values[name] = value
            return value

        for name in self._trees:
            value_of(name)


def read_entry(text):
    """The tree for what was typed: a formula, a plain number, or #ERROR! for anything else."""
    if text.startswith("="):
        try:
            return parse(text[1:])
        except ParseError:
            return Error(values.BAD)
    number = values.parse_number(text)
    return Error(values.BAD) if number is None else Number(number)
