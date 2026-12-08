class Robot:
    def __init__(self, width, height):
        self.w = width
        self.h = height
        self.loop = 2 * (width + height) - 4  # the number of border cells
        self.s = 0  # steps taken around the border; 0 is the start cell
        self.moved = False

    def step(self, num):
        self.s = (self.s + num) % self.loop
        self.moved = True

    def _locate(self):
        w, h, s = self.w, self.h, self.s
        if s == 0:
            return [0, 0], ("South" if self.moved else "East")
        if s <= w - 1:
            return [s, 0], "East"
        if s <= w + h - 2:
            return [w - 1, s - (w - 1)], "North"
        if s <= 2 * w + h - 3:
            return [w - 1 - (s - (w + h - 2)), h - 1], "West"
        return [0, h - 1 - (s - (2 * w + h - 3))], "South"

    def get_pos(self):
        return self._locate()[0]

    def get_dir(self):
        return self._locate()[1]
