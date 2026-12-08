"""Every submission the board receives, numbered in the order it arrived.

Support reads the log when a player disputes a score. The board uses the numbers to tell which of
two players reached a score first.
"""
from collections import deque


class Submission:
    __slots__ = ("number", "player", "score", "kept")

    def __init__(self, number, player, score):
        self.number = number
        self.player = player
        self.score = score
        self.kept = False

    def describe(self):
        mark = "kept" if self.kept else "not kept"
        return f"#{self.number} {self.player} {self.score} ({mark})"


class SubmissionLog:
    """Numbers submissions from 1 and remembers each player's latest few."""

    def __init__(self, per_player=20, numbered=0):
        self._count = numbered  # a restored board carries on from the snapshot's count
        self._kept = 0
        self._per_player = per_player
        self._recent = {}  # player -> their latest submissions, oldest first

    def record(self, player, score):
        """Numbers a submission and remembers it. It counts as not kept until mark_kept says so."""
        self._count += 1
        submission = Submission(self._count, player, score)
        recent = self._recent.get(player)
        if recent is None:
            recent = self._recent[player] = deque(maxlen=self._per_player)
        recent.append(submission)
        return submission

    def mark_kept(self, submission):
        if not submission.kept:
            submission.kept = True
            self._kept += 1

    def recent(self, player, n=5):
        """The player's latest n submissions, newest first."""
        found = list(self._recent.get(player, ()))
        found.reverse()
        return found[:n]

    @property
    def count(self):
        return self._count

    @property
    def kept(self):
        return self._kept
