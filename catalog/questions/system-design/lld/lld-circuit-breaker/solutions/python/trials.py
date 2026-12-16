class Trials:
    """Counts the trial calls let through while half-open."""

    def __init__(self):
        self.limit = 1
        self.started = 0
        self.passed = 0

    def reset(self):
        self.started = 0
        self.passed = 0

    def try_start(self):
        if self.started >= self.limit:
            return False
        self.started += 1
        return True

    def succeed(self):
        self.passed += 1
        return self.enough()

    def enough(self):
        return self.passed >= self.limit
