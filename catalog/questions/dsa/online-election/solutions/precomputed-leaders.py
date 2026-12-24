class TopVotedCandidate:
    def __init__(self, persons: list[int], times: list[int]):
        self.times = times
        self.leaders: list[int] = []
        counts: dict[int, int] = {}
        lead, lead_count = -1, 0
        for i in range(len(persons)):
            p = persons[i]
            count = counts.get(p, 0) + 1
            counts[p] = count
            # A tie goes to this candidate, because this vote is the newest one.
            if count >= lead_count:
                lead, lead_count = p, count
            self.leaders.append(lead)

    def q(self, t: int) -> int:
        # The last vote cast at or before t decides the leader at time t. It is always between lo and hi.
        lo, hi = 0, len(self.times) - 1
        while lo < hi:
            mid = (lo + hi + 1) // 2
            if self.times[mid] <= t:
                lo = mid
            else:
                hi = mid - 1
        return self.leaders[lo]
