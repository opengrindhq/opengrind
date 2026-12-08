from channels import Channels
from dispatcher import Dispatcher
from recipients import Recipients


class Notifier:
    """The class the tests call. It only passes calls along."""

    def __init__(self):
        self.channels = Channels()
        self.recipients = Recipients()
        self.dispatcher = Dispatcher(self.recipients, self.channels)

    def add_user(self, user):
        return self.recipients.add(user)

    def set_channel(self, user, channel, on):
        return self.recipients.set_channel(user, self.channels.get(channel), on)

    def send(self, alert_id, user, at):
        return self.dispatcher.submit(alert_id, user, at)

    def outbox(self, user):
        return self.dispatcher.outbox(user)

    def set_quiet(self, user, start, end):
        return self.recipients.set_quiet(user, start, end)

    def flush(self, at):
        return self.dispatcher.flush(at)

    def pending(self, user):
        return self.dispatcher.pending(user)

    def fail_next(self, channel, count):
        self.channels.fail_next(channel, count)

    def failed(self, user):
        return self.dispatcher.failed(user)

    def add_channel(self, channel, interrupts):
        return self.channels.add(channel, interrupts)
