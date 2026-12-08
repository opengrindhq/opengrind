class DiceCup:
    """Some dice with the same number of faces; a roll moves by the total of their faces."""

    def __init__(self, count, faces):
        self.count = count
        self.faces = faces

    @staticmethod
    def fits(count, faces):
        return 1 <= count <= 4 and 2 <= faces <= 12

    def steps(self, values):
        if len(values) != self.count or any(v < 1 or v > self.faces for v in values):
            return -1
        return sum(values)
