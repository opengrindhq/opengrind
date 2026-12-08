from schedule import Schedule


class AdScheduler:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.schedule = Schedule()

    def add_slot(self, slot, start, end):
        return self.schedule.add_slot(slot, start, end)

    def add_campaign(self, campaign, slot, quota):
        return self.schedule.add_campaign(campaign, slot, quota, 1)

    def add_weighted_campaign(self, campaign, slot, quota, weight):
        return self.schedule.add_campaign(campaign, slot, quota, weight)

    def next_ad(self, slot, now):
        picked = self.schedule.next_ad(slot, now)
        return "" if picked is None else picked.name

    def impressions(self, campaign):
        return self.schedule.impressions(campaign)

    def also_show(self, campaign, slot):
        return self.schedule.also_show(campaign, slot)

    def set_window(self, campaign, start, end):
        return self.schedule.set_window(campaign, start, end)
