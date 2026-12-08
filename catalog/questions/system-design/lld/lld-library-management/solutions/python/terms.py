class LoanTerms:
    """What one kind of item allows: its loan days and how a late return is fined."""

    def __init__(self, days, rate_per_day, cap):
        self.days = days
        self.rate_per_day = rate_per_day
        self.cap = cap

    def fine(self, late_days):
        if late_days <= 0:
            return 0
        if late_days > self.cap // self.rate_per_day:
            return self.cap
        return late_days * self.rate_per_day


TERMS = {"book": LoanTerms(21, 10, 500), "dvd": LoanTerms(7, 50, 1000)}


def terms_for(kind):
    return TERMS.get(kind)
