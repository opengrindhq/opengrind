"""One player's line on the board: their best score, and when they first reached it."""

MIN_SCORE = -1_000_000_000
MAX_SCORE = 1_000_000_000


def is_valid_score(score):
    """Scores are integers from MIN_SCORE to MAX_SCORE. Anything else is a client bug and is dropped."""
    if isinstance(score, bool) or not isinstance(score, int):
        return False
    return MIN_SCORE <= score <= MAX_SCORE


class Entry:
    __slots__ = ("name", "score", "reached")

    def __init__(self, name, score, reached):
        self.name = name
        self.score = score      # the player's best score so far
        self.reached = reached  # the number of the submission that set it

    def show(self):
        """How the entry reads in a listing: the id, a space, the score."""
        return f"{self.name} {self.score}"

    def __repr__(self):
        return f"Entry({self.name!r}, {self.score}, reached={self.reached})"
