from delivery import RETRY_AFTER, Delivery


class Dispatcher:
    """Turns an alert into deliveries, and keeps the ones that must wait."""

    def __init__(self, recipients, channels):
        self.recipients = recipients
        self.channels = channels
        self.seen = set()
        self.waiting = []
        self.outboxes = {}
        self.given_up = {}

    def submit(self, alert_id, user, at):
        preferences = self.recipients.get(user)
        if not alert_id or preferences is None or alert_id in self.seen:
            return 0
        self.seen.add(alert_id)
        sent = 0
        for channel in self.channels.in_order:
            if not preferences.wants(channel):
                continue
            delivery = Delivery(alert_id, user, channel, at)
            if self.deliver(delivery, at):
                sent += 1
            elif not delivery.spent():
                self.waiting.append(delivery)
        return sent

    def flush(self, at):
        sent = 0
        still = []
        for delivery in self.waiting:
            if delivery.due <= at and self.deliver(delivery, at):
                sent += 1
            elif not delivery.spent():
                still.append(delivery)
        self.waiting = still
        return sent

    def deliver(self, delivery, at):
        """One try. True if it went out; a held delivery uses no attempt."""
        if self.recipients.get(delivery.user).holds(delivery.channel, at):
            return False
        delivery.attempts += 1
        if delivery.channel.attempt():
            self.outboxes.setdefault(delivery.user, []).append(delivery.line())
            return True
        if delivery.spent():
            self.given_up.setdefault(delivery.user, []).append(delivery.line())
        else:
            delivery.due = at + RETRY_AFTER
        return False

    def pending(self, user):
        return sum(1 for delivery in self.waiting if delivery.user == user)

    def outbox(self, user):
        return list(self.outboxes.get(user, []))

    def failed(self, user):
        return list(self.given_up.get(user, []))
