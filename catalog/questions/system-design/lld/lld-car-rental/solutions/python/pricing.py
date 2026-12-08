class WeekendRule:
    """Makes each weekend day cost a percent more."""

    def __init__(self):
        self.percent = 0

    def adjust(self, total, start, end, rate):
        if self.percent == 0:
            return total
        weekend_days = sum(1 for day in range(start, end) if day % 7 >= 5)
        day_price = rate * (100 + self.percent) // 100
        return total + weekend_days * (day_price - rate)


class LongStayRule:
    """Takes a percent off the whole price of a long enough stay."""

    def __init__(self):
        self.min_days = 0
        self.percent_off = 0

    def adjust(self, total, start, end, rate):
        if self.min_days < 1 or end - start < self.min_days:
            return total
        return total * (100 - self.percent_off) // 100


class Pricing:
    """The day rate of each class, then the rules in order, each adjusting the total."""

    def __init__(self):
        self.rates = {}
        self.weekend = WeekendRule()
        self.long_stay = LongStayRule()
        self.rules = [self.weekend, self.long_stay]

    def set_rate(self, car_class, cents_per_day):
        if cents_per_day >= 0:
            self.rates[car_class] = cents_per_day

    def set_weekend_percent(self, percent):
        if percent >= 0:
            self.weekend.percent = percent

    def set_long_stay(self, min_days, percent_off):
        if min_days >= 1 and 0 <= percent_off <= 100:
            self.long_stay.min_days = min_days
            self.long_stay.percent_off = percent_off

    def quote(self, car_class, start, end):
        rate = self.rates.get(car_class, 0)
        total = (end - start) * rate
        for rule in self.rules:
            total = rule.adjust(total, start, end, rate)
        return total
