class Robot:
    def __init__(self, width, height):
        self.right = width - 1
        self.top = height - 1
        self.loop = 2 * (width + height) - 4  # the number of border cells
        # The step count at three of the corners, in walking order.
        self.corner1 = self.right
        self.corner2 = self.corner1 + self.top
        self.corner3 = self.corner2 + self.right
        self.s = 0  # steps taken around the border; 0 is the start cell
        self.moved = False

    def step(self, num):
        total = self.s + num
        self.s = total % self.loop
        self.moved = True

    def _locate(self):
        s = self.s
        if s == 0:
            x, y = 0, 0
            facing = "South" if self.moved else "East"
        elif s <= self.corner1:
            x, y = s, 0
            facing = "East"
        elif s <= self.corner2:
            past = s - self.corner1
            x, y = self.right, past
            facing = "North"
        elif s <= self.corner3:
            past = s - self.corner2
            x, y = self.right - past, self.top
            facing = "West"
        else:
            past = s - self.corner3
            x, y = 0, self.top - past
            facing = "South"
        return [x, y], facing

    def get_pos(self):
        return self._locate()[0]

    def get_dir(self):
        return self._locate()[1]
