import bisect


class TopVotedCandidate:
    # Wrong on purpose: the answer is the candidate who cast the latest vote at or before t.
    def __init__(self, persons: list[int], times: list[int]):
        self.persons = persons
        self.times = times

    def q(self, t: int) -> int:
        return self.persons[bisect.bisect_right(self.times, t) - 1]
