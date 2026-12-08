class BlockRotation:
    """Each campaign gets up to its weight in turns in a row, then the front moves on."""

    def __init__(self):
        self.cursor = 0
        self.used = 0

    def pick(self, entries, now):
        n = len(entries)
        for step in range(n):
            i = (self.cursor + step) % n
            campaign = entries[i]
            if not campaign.can_show(now):
                continue
            if step > 0:
                self.used = 0
            self.used += 1
            if self.used >= campaign.weight:
                self.cursor = (i + 1) % n
                self.used = 0
            else:
                self.cursor = i
            return campaign
        return None
