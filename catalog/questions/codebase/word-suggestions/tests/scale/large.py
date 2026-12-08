"""The scale phase's large tests. Each takes the shared seeded `rng` and returns one test's calls and inputs."""

SYLLABLES = ["ka", "ri", "mo", "sen", "ta", "lu", "ver", "no", "pi", "dra", "el", "os",
             "quin", "ba", "tor", "me", "sa", "li", "gro", "fe", "un", "zi", "co", "ha"]


class _Story:
    def __init__(self):
        self.calls, self.inputs = ["Suggester"], [[]]

    def call(self, name, *args):
        self.calls.append(name)
        self.inputs.append(list(args))

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def _token(rng, low, high):
    return "".join(SYLLABLES[rng.int(0, len(SYLLABLES) - 1)] for _ in range(rng.int(low, high)))


def _word(rng):
    word = _token(rng, 2, 4)
    if rng.int(1, 5) == 1:
        word += " " + _token(rng, 1, 2)
    return word


def _words(rng, n, make):
    seen, out = set(), []
    while len(out) < n:
        word = make(rng)
        if word not in seen:
            seen.add(word)
            out.append(word)
    return out


def _type(s, rng, word, start=1):
    """One person typing word a character at a time, from start characters, and stopping somewhere."""
    stop = rng.int(min(len(word), start + 1), len(word))
    k = rng.int(5, 10)
    for end in range(start, stop + 1):
        typed = word[:end]
        if rng.int(1, 10) == 1:
            typed = typed.upper()
        s.call("suggest", typed, k)


def day_of_typing(rng):
    """30,000 words, then 3,000 people typing: each keystroke asks for suggestions, and each search adds to a count."""
    s = _Story()
    known = _words(rng, 30_000, _word)
    for word in known:
        s.call("add", word, rng.int(1, 1_000))
    for person in range(3_000):
        if rng.int(1, 10) <= 7:
            word = known[rng.int(0, len(known) - 1)]
        else:
            word = _word(rng)
            known.append(word)
        _type(s, rng, word)
        s.call("add", word, 1)
        if person % 25 == 24:
            gone = known.pop(rng.int(0, len(known) - 1))
            s.call("remove", gone)
            s.call("suggest", gone[:2], 10)
    s.call("suggest", "", 10)
    return s.args()


def breaking_news(rng):
    """10,000 words, then 25,000 phrases that all start with "storm warning ", nearly all on the same few counts, then 2,500 people typing one."""
    s = _Story()
    for word in _words(rng, 10_000, _word):
        s.call("add", word, rng.int(1, 1_000))
    phrases = _words(rng, 25_000, lambda r: "storm warning " + _token(r, 2, 4))
    for phrase in phrases:
        s.call("add", phrase, rng.int(1, 3))
    for person in range(2_500):
        if rng.int(1, 10) <= 8:
            phrase = phrases[rng.int(0, len(phrases) - 1)]
        else:
            phrase = "storm warning " + _token(rng, 2, 4)
            phrases.append(phrase)
        _type(s, rng, phrase)
        s.call("add", phrase, 1)
        if person % 20 == 19:
            s.call("remove", phrases[rng.int(0, len(phrases) - 1)])
    s.call("suggest", "storm", 10)
    return s.args()
