import bisect


class TopVotedCandidate:
    def __init__(self, persons: list[int], times: list[int]):
        self.times = times
        self.leaders: list[int] = []
        counts: dict[int, int] = {}
        lead, lead_count = -1, 0
        for p in persons:
            counts[p] = counts.get(p, 0) + 1
            # A tie goes to this candidate, because this vote is the newest one.
            if counts[p] >= lead_count:
                lead, lead_count = p, counts[p]
            self.leaders.append(lead)

    def q(self, t: int) -> int:
        # The last vote cast at or before t decides the leader at time t.
        return self.leaders[bisect.bisect_right(self.times, t) - 1]
