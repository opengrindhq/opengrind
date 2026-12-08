"""The scale phase's large tests: busy sale days. Each takes the shared seeded `rng` and returns one test's calls and inputs."""


class _Day:
    def __init__(self):
        self.calls, self.inputs = ["TicketStore"], [[]]

    def __getattr__(self, name):
        def call(*args):
            self.calls.append(name)
            self.inputs.append(list(args))
        return call

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def _seats(rng, capacity, count):
    return sorted(rng.sample(range(1, capacity + 1), count))


def _sale(rng, d, events, capacity, buyers, steps, mix, step_seconds):
    """Buyers hold, buy and ask for the seats left, while the clock creeps on. mix is the percent of each kind of step."""
    hold, cart, pay, left = mix
    for i in range(steps):
        buyer = f"b{rng.int(1, buyers)}"
        event = events[rng.int(0, len(events) - 1)]
        r = rng.int(1, 100)
        if r <= hold:
            d.hold(buyer, event, _seats(rng, capacity, rng.int(1, 3)))
        elif r <= hold + cart:
            d.add_to_cart(buyer, event, rng.int(1, capacity))
        elif r <= hold + cart + pay:
            d.checkout(buyer, "SALE" if rng.int(0, 1) else "")
        elif r <= hold + cart + pay + left:
            d.seats_left(event)
        else:
            d.advance(rng.int(*step_seconds))


def many_buyers(rng):
    """300 events of 400 seats and 4,000 buyers. The clock moves slowly, so tens of thousands of seats are held at once."""
    d = _Day()
    events = [f"e{n}" for n in range(1, 301)]
    for n, event in enumerate(events):
        d.add_event(event, f"2027-{n % 12 + 1}-{n % 28 + 1} {n % 24}:00", 400, rng.int(10, 90) * 100)
    d.add_code("SALE", 15)
    _sale(rng, d, events, 400, 4_000, 90_000, (70, 12, 6, 10), (0, 2))
    for event in events[::10]:
        d.seats_left(event)
    return d.args()


def big_venues(rng):
    """4 venues of 50,000 seats and 2,000 buyers, asking for the seats left over and over while holds come and go."""
    d = _Day()
    events = ["arena", "stadium", "park", "hall"]
    for n, event in enumerate(events):
        d.add_event(event, f"2027-7-{n + 1} 20:00", 50_000, 4500)
    d.add_code("SALE", 20)
    _sale(rng, d, events, 50_000, 2_000, 30_000, (40, 8, 4, 45), (1, 60))
    for event in events:
        d.seats_left(event)
    return d.args()
