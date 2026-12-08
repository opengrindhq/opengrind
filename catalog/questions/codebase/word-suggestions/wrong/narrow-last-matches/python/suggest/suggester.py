"""The suggestion service: the search box sends each search, and asks for suggestions as people type.

    box = Suggester()
    box.add("rain", 12)
    box.add("rainbow", 30)
    box.suggest("rai", 5)    # ["rainbow", "rain"]
"""
from . import ranking, report, wordfile, words
from .searchlog import SearchLog
from .tree import PrefixTree

MAX_COUNT = 1_000_000


class Suggester:
    def __init__(self):
        self._tree = PrefixTree()
        self._log = SearchLog()
        self._last_prefix = None  # the last keystroke's prefix and matches
        self._last_matches = []

    @classmethod
    def load(cls, text):
        """A service as last night's word file left it. Raises wordfile.WordFileError for a damaged file."""
        box = cls()
        for word, count in wordfile.read(text):
            box._tree.put(word, count)
        return box

    def add(self, word, count):
        """Counts count more searches for word. A word not seen before starts with count."""
        word = words.clean(word)
        if word is None or not isinstance(count, int) or not 1 <= count <= MAX_COUNT:
            self._log.ignored()
            return
        self._tree.put(word, self._tree.count(word) + count)
        self._log.record(word, count)
        self._last_prefix = None

    def count(self, word):
        """How many times word has been searched, or 0."""
        word = words.clean(word)
        return 0 if word is None else self._tree.count(word)

    def remove(self, word):
        """Takes word and its count out of the service. Words that start with it stay."""
        word = words.clean(word)
        if word is not None:
            self._tree.remove(word)
            self._last_prefix = None

    def suggest(self, prefix, k):
        """Up to k words that start with prefix, in the order the box shows them."""
        prefix = words.clean_prefix(prefix)
        if prefix is None:
            return []
        if self._last_prefix is not None and prefix.startswith(self._last_prefix):
            matches = [m for m in self._last_matches if m.word.startswith(prefix)]
        else:
            matches = self._tree.words_under(prefix)
        self._last_prefix, self._last_matches = prefix, matches
        return ranking.best(matches, k)

    # The support console and the nightly job.

    def describe(self, prefix, k=ranking.MAX_SUGGESTIONS):
        """The suggestions for prefix as a table, with each word's count."""
        rows = [(word, self.count(word)) for word in self.suggest(prefix, k)]
        return report.table(f"suggestions for {prefix!r}", rows)

    def top_words(self, n=20):
        """The n most searched words overall, as a table."""
        rows = [(match.word, match.count) for match in ranking.ranked(self._tree.words())[:n]]
        return report.table("most searched", rows)

    def tail(self):
        """How the counts spread: a few words searched often, most searched rarely."""
        return report.bands(match.count for match in self._tree.words())

    def growth(self):
        return report.by_first_character(self._tree.words())

    def busiest(self, n=10):
        """What people have searched most in the last few hundred searches, as a table."""
        return report.table("busiest lately", self._log.busiest(n))

    def latest(self, n=20):
        return [f"{word} +{count}" for word, count in self._log.latest(n)]

    def export(self):
        """Tonight's word file."""
        return wordfile.write(ranking.ranked(self._tree.words()))

    def stats(self):
        return {"words": len(self._tree), "nodes": self._tree.size(), **self._log.totals()}
