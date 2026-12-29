class SORTracker:
    def __init__(self):
        self.places = []  # in the order they were added
        self.asked = 0    # how many get calls so far

    def add(self, name: str, score: int) -> None:
        self.places.append((name, score))

    def get(self) -> str:
        self.asked += 1
        # Higher score first; on a tie, the smaller name first.
        ranking = sorted(self.places, key=lambda place: (-place[1], place[0]))
        return ranking[self.asked - 1][0]
