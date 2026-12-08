"""The scale phase's large tests. Each takes the shared seeded `rng` and returns one test's calls and inputs."""


def _letters(number):
    letters = ""
    while number > 0:
        number, rest = divmod(number - 1, 26)
        letters = chr(ord("A") + rest) + letters
    return letters


class _Story:
    def __init__(self):
        self.calls, self.inputs = ["Sheet"], [[]]

    def set(self, cell, text):
        self.calls.append("set")
        self.inputs.append([cell, text])

    def get(self, cell):
        self.calls.append("get")
        self.inputs.append([cell])

    def evaluated(self):
        self.calls.append("evaluated")
        self.inputs.append([])

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def long_chain(rng):
    """A1 is a number and each cell below adds to the one above, down to A200000. Then A1 changes."""
    n = 200_000
    s = _Story()
    s.set("A1", str(rng.int(1, 9)))
    for row in range(2, n + 1):
        s.set(f"A{row}", f"=A{row - 1}+{rng.int(1, 3)}")
    s.set("A1", str(rng.int(10, 99)))
    s.get(f"A{n}")
    s.get(f"A{n // 2}")
    s.evaluated()
    return s.args()


def _block_formula(rng, column, row):
    """Row 1 of a block is a number; every tenth row sums the nine above it; the rest add to the row above."""
    if row == 1:
        return str(rng.int(1, 50))
    if row % 10 == 0:
        return f"=SUM({column}{row - 9}:{column}{row - 1})"
    if row % 10 == 1:
        return f"=MIN({column}{row - 1},{rng.int(100, 999)})"
    return f"={column}{row - 1}+{rng.int(1, 9)}"


def many_small_edits(rng):
    """1,000 separate blocks of 100 cells, one column each, then 10,000 changes, each inside one block."""
    blocks, height, changes = 1_000, 100, 10_000
    s = _Story()
    columns = [_letters(b + 1) for b in range(blocks)]
    for column in columns:
        for row in range(1, height + 1):
            s.set(f"{column}{row}", _block_formula(rng, column, row))
    for _ in range(changes):
        column = columns[rng.int(0, blocks - 1)]
        row = rng.int(1, height)
        s.set(f"{column}{row}", _block_formula(rng, column, row))
    s.evaluated()
    for _ in range(4):
        s.get(f"{columns[rng.int(0, blocks - 1)]}{height}")
    s.get(f"{columns[-1]}{height}")
    return s.args()


def ladder_of_diamonds(rng):
    """40 diamonds stacked: A(k) is read by B(k) and C(k), and A(k+1) reads both. Then the top cell changes."""
    diamonds = 40
    s = _Story()
    s.set("A1", "1")
    for k in range(1, diamonds + 1):
        s.set(f"B{k}", f"=A{k}")
        s.set(f"C{k}", f"=A{k}")
        s.set(f"A{k + 1}", f"=B{k}+C{k}")
    for _ in range(3):
        s.set("A1", str(rng.int(2, 9)))
    s.get(f"A{diamonds + 1}")
    s.get(f"B{diamonds // 2}")
    s.evaluated()
    return s.args()
