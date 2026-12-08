"""The sheet: what was typed into each cell, and what each cell shows.

A change works out only the cell that changed and the cells that read it, directly or through other cells,
each once and after everything it reads. Nothing here recurses, so a chain of any length fits.
"""
from . import addresses, values
from .evaluate import evaluate
from .parser import Error, Number, ParseError, cells_read, parse


class Sheet:
    def __init__(self):
        self._entries = {}  # name -> the text as typed
        self._trees = {}    # name -> its parsed tree
        self._values = {}   # name -> its value, as of the last change
        self._reads = {}    # name -> the cells its formula reads
        self._readers = {}  # name -> the cells whose formulas read it
        self._evaluated = 0

    def set(self, cell, text):
        """Types text into a cell. A formula starts with =; an empty text clears the cell."""
        name = cell.strip().upper()
        if addresses.parse(name) is None:
            return
        text = text.strip()
        for read in self._reads.pop(name, ()):
            readers = self._readers[read]
            readers.discard(name)
            if not readers:
                del self._readers[read]
        if text:
            tree = read_entry(text)
            self._entries[name] = text
            self._trees[name] = tree
            reads = cells_read(tree)
            if reads:
                self._reads[name] = reads
                for read in reads:
                    self._readers.setdefault(read, set()).add(name)
        else:
            self._entries.pop(name, None)
            self._trees.pop(name, None)
        self._update(name)

    def get(self, cell):
        """What the cell shows. It works nothing out."""
        return values.show(self._values.get(cell.strip().upper()))

    def evaluated(self):
        """How many cells the last change worked out."""
        return self._evaluated

    def _update(self, start):
        """Works out the changed cell, then pushes the change on to each cell that reads it."""
        count = 0
        stack = [(start, frozenset())]
        while stack:
            name, path = stack.pop()
            count += 1
            if name in path:
                self._values[name] = values.CYCLE
                continue
            tree = self._trees.get(name)
            if tree is None:
                self._values.pop(name, None)
            else:
                self._values[name] = evaluate(tree, self._values.get)
            for reader in self._readers.get(name, ()):
                stack.append((reader, path | {name}))
        self._evaluated = count

def read_entry(text):
    """The tree for what was typed: a formula, a plain number, or #ERROR! for anything else."""
    if text.startswith("="):
        try:
            return parse(text[1:])
        except ParseError:
            return Error(values.BAD)
    number = values.parse_number(text)
    return Error(values.BAD) if number is None else Number(number)
