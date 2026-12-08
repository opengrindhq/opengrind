MAX_ATTEMPTS = 3
RETRY_AFTER = 10  # minutes after a failed attempt


class Delivery:
    """One alert on one channel for one user, until it goes out or is given up."""

    def __init__(self, alert_id, user, channel, due):
        self.alert_id = alert_id
        self.user = user
        self.channel = channel
        self.attempts = 0
        self.due = due

    def spent(self):
        return self.attempts >= MAX_ATTEMPTS

    def line(self):
        return f"{self.channel.name} {self.alert_id}"
