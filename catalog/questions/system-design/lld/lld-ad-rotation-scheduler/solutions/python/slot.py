from rotation import BlockRotation


class Slot:
    """One banner slot: its window, its campaigns in the order added, and the rule that picks the next one."""

    def __init__(self, name, window):
        self.name = name
        self.window = window
        self.entries = []
        self.rotation = BlockRotation()

    def add(self, campaign):
        self.entries.append(campaign)

    def has(self, campaign):
        return any(e is campaign for e in self.entries)

    def serve(self, now):
        if not self.window.contains(now):
            return None
        campaign = self.rotation.pick(self.entries, now)
        if campaign is not None:
            campaign.show()
        return campaign
