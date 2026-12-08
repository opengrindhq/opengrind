import bisect


class TopVotedCandidate:
    # Wrong on purpose: a tie keeps whoever was already leading.
    def __init__(self, persons: list[int], times: list[int]):
        self.times = times
        self.leaders: list[int] = []
        counts: dict[int, int] = {}
        lead, lead_count = -1, 0
        for p in persons:
            counts[p] = counts.get(p, 0) + 1
            if counts[p] > lead_count:
                lead, lead_count = p, counts[p]
            self.leaders.append(lead)

    def q(self, t: int) -> int:
        return self.leaders[bisect.bisect_right(self.times, t) - 1]
