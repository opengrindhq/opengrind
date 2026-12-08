"""The scale phase's large tests: a busy year in the warehouse. Each takes the shared seeded `rng` and returns one test's calls and inputs."""

MONTH_DAYS = (31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31)
YEAR = [f"2027-{month:02d}-{day:02d}" for month, days in enumerate(MONTH_DAYS, 1) for day in range(1, days + 1)]


class _Year:
    """Records calls, with a day that only moves forward."""

    def __init__(self):
        self.calls, self.inputs = ["InventoryLedger"], [[]]

    def __getattr__(self, name):
        def call(*args):
            self.calls.append(name)
            self.inputs.append(list(args))
        return call

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def _cost(rng):
    return f"{rng.int(1, 40)}.{rng.int(0, 999):03d}"


def _day(step, steps):
    return YEAR[step * len(YEAR) // steps]


def long_shelf(rng):
    """One item delivered in 80,000 small lots and shipped about as fast as it comes in, so used-up lots pile up at the front."""
    y = _Year()
    steps = 160_000
    for step in range(steps):
        day = _day(step, steps)
        if step % 2 == 0:
            y.receive(day, "bolt", rng.int(1, 3), _cost(rng))
        else:
            y.ship(day, ["bolt"], [rng.int(1, 3)])
    y.on_hand("bolt")
    y.value("bolt")
    return y.args()


def stock_checks(rng):
    """Two items with 20,000 lots each on the shelf, and their value asked for 90,000 times while a few moves come in."""
    y = _Year()
    items = ["bolt", "nut"]
    for n in range(40_000):
        y.receive(YEAR[0], items[n % 2], rng.int(1, 20), _cost(rng))
    steps = 90_000
    for step in range(steps):
        day = _day(step, steps)
        item = items[rng.int(0, 1)]
        r = rng.int(1, 100)
        if r <= 3:
            y.receive(day, item, rng.int(1, 20), _cost(rng))
        elif r <= 6:
            y.ship(day, [item], [rng.int(1, 30)])
        else:
            y.value(item)
    return y.args()


def month_end_reports(rng):
    """60,000 shipments of one item, four lines each, over a year, then 50,000 questions about the cost of goods over most of it."""
    y = _Year()
    y.receive(YEAR[0], "bolt", 1_000_000, "1.125")
    steps = 60_000
    for step in range(steps):
        y.ship(_day(step, steps), ["bolt"] * 4, [rng.int(1, 4) for _ in range(4)])
    y.return_units(YEAR[-1], steps, "bolt", 1)
    for _ in range(50_000):
        first = rng.int(0, 90)
        last = rng.int(270, len(YEAR) - 1)
        y.cost_of_goods("bolt", YEAR[first], YEAR[last])
    return y.args()


def undo_as_you_go(rng):
    """30,000 lots on the shelf, then 30,000 moves, a third of them undone straight away, with the stock and value checked as clerks go."""
    y = _Year()
    for n in range(30_000):
        y.receive(YEAR[0], "bolt", rng.int(1, 5), _cost(rng))
    shipped = 0
    steps = 30_000
    for step in range(steps):
        day = _day(step, steps)
        r = rng.int(1, 100)
        if r <= 40:
            y.ship(day, ["bolt"], [rng.int(1, 6)])
            shipped += 1
        elif r <= 55 and shipped:
            y.return_units(day, rng.int(1, shipped), "bolt", 1)
        elif r <= 65:
            y.count(day, "bolt", 100_000 + rng.int(0, 50))
        elif r <= 75:
            y.receive(day, "bolt", rng.int(1, 5), _cost(rng))
        else:
            y.undo()
        if step % 50 == 0:
            y.on_hand("bolt")
            y.value("bolt")
    return y.args()
