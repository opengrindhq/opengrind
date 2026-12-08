class TopVotedCandidate:
    def __init__(self, persons: list[int], times: list[int]):
        self.persons = persons
        self.times = times

    def q(self, t: int) -> int:
        # Replay the votes cast by time t, from the start, for every query.
        counts: dict[int, int] = {}
        lead, lead_count = -1, 0
        for p, when in zip(self.persons, self.times):
            if when > t:
                break
            counts[p] = counts.get(p, 0) + 1
            if counts[p] >= lead_count:
                lead, lead_count = p, counts[p]
        return lead
