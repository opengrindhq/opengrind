class CountIntervals:
    def __init__(self):
        self.intervals = []

    def add(self, left, right):
        self.intervals.append((left, right))

    def count(self):
        covered = 0
        run_left = run_right = None
        for left, right in sorted(self.intervals):
            if run_right is None or left > run_right:
                if run_right is not None:
                    covered += run_right - run_left + 1
                run_left, run_right = left, right
            else:
                run_right = max(run_right, right)
        if run_right is not None:
            covered += run_right - run_left + 1
        return covered
