class Rules:
    """The limits of one format of the game."""

    def __init__(self, max_overs):
        self.max_overs = max_overs
        self.wickets_to_close = 10

    def ball_limit(self):
        return self.max_overs * 6 if self.max_overs > 0 else -1
