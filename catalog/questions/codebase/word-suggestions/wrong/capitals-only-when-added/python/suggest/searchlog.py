"""The latest searches, for the support console. Suggestions never read it.

Support opens it when someone asks why a word is, or isn't, suggested.
"""
from collections import deque


class SearchLog:
    def __init__(self, keep=200):
        self._latest = deque(maxlen=keep)  # (word, count), oldest first
        self._searches = 0
        self._ignored = 0

    def record(self, word, count):
        self._latest.append((word, count))
        self._searches += count

    def ignored(self):
        """Counts a search the service turned away: a word or count it doesn't take."""
        self._ignored += 1

    def latest(self, n=20):
        """The latest n searches, newest first."""
        found = list(self._latest)
        found.reverse()
        return found[:n]

    def busiest(self, n=10):
        """The words searched most among the latest searches, with their searches, most first."""
        tally = {}
        for word, count in self._latest:
            tally[word] = tally.get(word, 0) + count
        order = sorted(tally.items(), key=lambda item: (-item[1], item[0]))
        return order[:n]

    def totals(self):
        return {"searches": self._searches, "ignored": self._ignored}
