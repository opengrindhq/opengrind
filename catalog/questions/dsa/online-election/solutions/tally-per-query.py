class TopVotedCandidate:
    def __init__(self, persons: list[int], times: list[int]):
        self.persons = persons
        self.times = times

    def q(self, t: int) -> int:
        # Replay the votes cast by time t, from the first one, for every query.
        counts: dict[int, int] = {}
        lead, lead_count = -1, 0
        i = 0
        while i < len(self.times) and self.times[i] <= t:
            p = self.persons[i]
            count = counts.get(p, 0) + 1
            counts[p] = count
            # A tie goes to this candidate, because this vote is the newest one.
            if count >= lead_count:
                lead, lead_count = p, count
            i += 1
        return lead
