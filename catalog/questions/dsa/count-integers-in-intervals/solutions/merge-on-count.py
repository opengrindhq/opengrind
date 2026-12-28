class CountIntervals:
    def __init__(self):
        self.intervals = []

    def add(self, left, right):
        self.intervals.append((left, right))

    def count(self):
        ordered = sorted(self.intervals)
        covered = 0  # how many integers the finished runs hold
        run_left = run_right = None  # the run being grown
        for left, right in ordered:
            if run_right is None or left > run_right:
                if run_right is not None:
                    covered += run_right - run_left + 1
                run_left, run_right = left, right
            else:
                run_right = max(run_right, right)
        if run_right is not None:
            covered += run_right - run_left + 1
        return covered
