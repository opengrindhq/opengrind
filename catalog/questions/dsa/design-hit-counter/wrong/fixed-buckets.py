class HitCounter:
    # Wrong on purpose: one count per fixed 300-second block, and only the query's own block is read.
    def __init__(self):
        self.blocks = {}

    def hit(self, timestamp):
        block = timestamp // 300
        self.blocks[block] = self.blocks.get(block, 0) + 1

    def get_hits(self, timestamp):
        return self.blocks.get(timestamp // 300, 0)
