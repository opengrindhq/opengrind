class Votes:
    """Who voted what on which id. It knows nothing about the kind of post."""

    def __init__(self):
        self.by_target = {}

    def cast(self, user, target, value):
        voters = self.by_target.setdefault(target, {})
        if voters.get(user) == value:
            return False
        voters[user] = value
        return True

    def retract(self, user, target):
        return self.by_target.get(target, {}).pop(user, None) is not None

    def score(self, target):
        return sum(self.by_target.get(target, {}).values())
