"""The scale phase's large tests. Each takes the shared seeded `rng` and returns one test's calls and inputs."""

DIGITS = "0123456789abcdefghijklmnopqrstuvwxyz"


def _short(number):
    """A number in base 36, for short package names."""
    text = ""
    while True:
        number, rest = divmod(number, 36)
        text = DIGITS[rest] + text
        if number == 0:
            return text


class _Story:
    def __init__(self):
        self.calls, self.inputs = ["Installer"], [[]]

    def publish(self, name, version, requires=""):
        self.calls.append("publish")
        self.inputs.append([name, version, requires])

    def install(self, name, wanted=""):
        self.calls.append("install")
        self.inputs.append([name, wanted])

    def remove(self, name):
        self.calls.append("remove")
        self.inputs.append([name])

    def installed(self):
        self.calls.append("installed")
        self.inputs.append([])

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def deep_chain(rng):
    """205,000 packages, each requiring the next. Install the first, then remove it."""
    n = 205_000
    s = _Story()
    names = [f"c{_short(i)}" for i in range(n)]
    for i in range(n - 1, -1, -1):
        s.publish(names[i], str(rng.int(1, 9)), names[i + 1] if i + 1 < n else "")
    s.install(names[0])
    s.remove(names[0])
    s.installed()
    return s.args()


def _versions(rng, count):
    """`count` different versions, as text, in the order published."""
    seen = set()
    while len(seen) < count:
        seen.add((rng.int(1, 3), rng.int(0, 30), rng.int(0, 9)))
    versions = [f"{a}.{b}.{c}" for a, b, c in seen]
    versions.sort()
    rng.shuffle(versions)
    return versions


def busy_registry(rng):
    """1,500 small families of 5 packages, 6 releases each: 45,000 releases. Then 15,000 rounds of installing a
    family's top package and usually removing it again, so the installer picks releases about 70,000 times."""
    families, rounds = 1_500, 15_000
    s = _Story()
    tops = []
    for f in range(families):
        a, b, c, d, e = (f"{_short(f)}-{part}" for part in "abcde")
        tops.append(a)
        published = {}

        def some(name):
            """One published version of the package, as its three numbers."""
            return published[name][rng.int(0, len(published[name]) - 1)].split(".")

        for name, requires in ((e, lambda: ""), (d, lambda: ""),
                               (c, lambda: f"{d}, {e} ~{'.'.join(some(e)[:2])}.0"),
                               (b, lambda: f"{d} ^{some(d)[0]}.0.0"),
                               (a, lambda: f"{b} ^{some(b)[0]}.0, {c} >={'.'.join(some(c))}")):
            published[name] = _versions(rng, 6)
            for version in published[name]:
                s.publish(name, version, requires())
    for _ in range(rounds):
        top = tops[rng.int(0, families - 1)]
        s.install(top)
        if rng.int(0, 9) > 0:
            s.remove(top)
    s.installed()
    return s.args()


def many_removes(rng):
    """10,000 apps, each requiring two packages of its own and a shared base. Install every app, then remove them
    all in a random order."""
    apps = 10_000
    s = _Story()
    s.publish("base", "2.4.1")
    s.publish("base", "1.9.0")
    order = list(range(apps))
    for k in order:
        app, own, extra = (f"{part}{_short(k)}" for part in "apq")
        s.publish(extra, f"1.{rng.int(0, 9)}.0")
        s.publish(own, f"2.{rng.int(0, 9)}.0", f"{extra}, base ^2.0.0")
        s.publish(app, "1.0.0", f"{own} ^2.0.0, base")
    rng.shuffle(order)
    for k in order:
        s.install(f"a{_short(k)}")
    rng.shuffle(order)
    for i, k in enumerate(order):
        s.remove(f"a{_short(k)}")
        if i == apps // 2:
            s.installed()
    s.installed()
    return s.args()
