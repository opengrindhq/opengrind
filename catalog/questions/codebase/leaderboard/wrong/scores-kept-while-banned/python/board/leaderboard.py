"""The leaderboard service: players submit scores, and the game asks where they stand.

    board = Leaderboard()
    board.submit("ana", 120)
    board.submit("ben", 90)
    board.rank("ben")        # 2
    board.top(10)            # ["ana 120", "ben 90"]
"""
from . import names, report, snapshot, window
from .entry import Entry, is_valid_score
from .log import SubmissionLog
from .standings import Standings


class Leaderboard:
    def __init__(self):
        self._standings = Standings()
        self._log = SubmissionLog()
        self._banned = {}  # player id -> their entry when banned, or None if they had none

    @classmethod
    def restore(cls, text):
        """A board as a backup left it. Raises snapshot.SnapshotError for a damaged backup."""
        entries, submissions = snapshot.read(text)
        board = cls()
        board._log = SubmissionLog(numbered=submissions)
        for entry in entries:
            board._standings.add(entry)
        return board

    def submit(self, player, score):
        """Takes the score of one finished game. The board keeps each player's best."""
        if not names.is_valid(player) or not is_valid_score(score):
            return
        submission = self._log.record(player, score)
        if player in self._banned:
            held = self._banned[player]
            if held is None:
                self._banned[player] = Entry(player, score, submission.number)
            elif score > held.score:
                held.score, held.reached = score, submission.number
            return
        entry = self._standings.get(player)
        if entry is not None and score <= entry.score:
            return
        if entry is None:
            self._standings.add(Entry(player, score, submission.number))
        else:
            self._standings.raise_score(entry, score, submission.number)
        self._log.mark_kept(submission)

    def ban(self, player):
        """Takes a player off the board and ignores their scores until unban. Works on ids not seen yet too."""
        if not names.is_valid(player) or player in self._banned:
            return
        entry = self._standings.get(player)
        if entry is not None:
            self._standings.remove(entry)
        self._banned[player] = entry

    def unban(self, player):
        """Puts a banned player back with the score they had, reached when it was first reached."""
        if player not in self._banned:
            return
        entry = self._banned.pop(player)
        if entry is not None:
            self._standings.add(entry)

    def rank(self, player):
        """1 for the leader, 2 for the next, and so on; 0 for a player who isn't on the board."""
        index = self._standings.index_of(player)
        return 0 if index is None else index + 1

    def top(self, k):
        return window.first(self._standings.ordered(), k)

    def around(self, player, distance):
        index = self._standings.index_of(player)
        if index is None:
            return []
        return window.around(self._standings.ordered(), index, distance)

    def page(self, number, size=50):
        """One page of the full board, for the game's standings screen."""
        return window.page(self._standings.ordered(), number, size)

    # The support console and the nightly backup.

    def describe(self, k=20):
        """The top k as a table."""
        return report.table(self._standings.ordered()[:k])

    def describe_player(self, player, distance=5):
        """The players near one player as a table, with their real places."""
        index = self._standings.index_of(player)
        if index is None:
            return f"{player} is not on the board"
        start = max(0, index - distance)
        return report.table(self._standings.ordered()[start:index + distance + 1], first_place=start + 1)

    def find(self, prefix, limit=10):
        """Ids on the board that start with prefix, best placed first."""
        found = []
        for entry in self._standings.ordered():
            if entry.name.startswith(prefix):
                found.append(entry.name)
                if len(found) == limit:
                    break
        return found

    def history(self, player, n=5):
        return report.history(player, self._log.recent(player, n))

    def backup(self):
        return snapshot.write(self._standings.ordered(), self._log.count)

    def stats(self):
        return {"players": len(self._standings), "submissions": self._log.count, "kept": self._log.kept}
