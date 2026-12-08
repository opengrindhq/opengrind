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
        """Forgets the values of the changed cell and its readers, then works each one out again, reads first."""
        affected = set()

        def mark(name):
            affected.add(name)
            for reader in self._readers.get(name, ()):
                if reader not in affected:
                    mark(reader)

        mark(start)
        for name in affected:
            self._values.pop(name, None)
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

        for name in affected:
            value_of(name)
        self._evaluated = len(affected)

def read_entry(text):
    """The tree for what was typed: a formula, a plain number, or #ERROR! for anything else."""
    if text.startswith("="):
        try:
            return parse(text[1:])
        except ParseError:
            return Error(values.BAD)
    number = values.parse_number(text)
    return Error(values.BAD) if number is None else Number(number)
