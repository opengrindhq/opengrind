from models import Campaign, Window
from slot import Slot


class Schedule:
    """Owns the slots and the campaigns by name, and checks every request before it changes anything."""

    def __init__(self):
        self.slots = {}
        self.campaigns = {}

    def add_slot(self, name, start, end):
        if not name or name in self.slots or start < 0 or end <= start:
            return False
        self.slots[name] = Slot(name, Window(start, end))
        return True

    def add_campaign(self, name, slot_name, quota, weight):
        slot = self.slots.get(slot_name)
        if not name or name in self.campaigns or slot is None or quota < 0 or weight < 1:
            return False
        campaign = Campaign(name, quota, weight)
        self.campaigns[name] = campaign
        slot.add(campaign)
        return True

    def also_show(self, name, slot_name):
        campaign = self.campaigns.get(name)
        slot = self.slots.get(slot_name)
        if campaign is None or slot is None or slot.has(campaign):
            return False
        slot.add(campaign)
        return True

    def set_window(self, name, start, end):
        campaign = self.campaigns.get(name)
        if campaign is None or start < 0 or end <= start:
            return False
        campaign.window = Window(start, end)
        return True

    def next_ad(self, slot_name, now):
        slot = self.slots.get(slot_name)
        return None if slot is None else slot.serve(now)

    def impressions(self, name):
        campaign = self.campaigns.get(name)
        return 0 if campaign is None else campaign.shown
