class Pricing:
    def __init__(self):
        self.cents_per_hour = {}

    def set_rate(self, size, cents_per_hour):
        self.cents_per_hour[size] = cents_per_hour

    def fee(self, ticket, now):
        started_hours = (now - ticket.since + 59) // 60
        return started_hours * self.cents_per_hour.get(ticket.spot.size, 0)
