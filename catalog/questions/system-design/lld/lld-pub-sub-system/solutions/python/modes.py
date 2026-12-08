class EveryMessage:
    """Queues every message."""

    def deliver(self, mailbox, message):
        mailbox.offer(message)


class LatestOnly:
    """Keeps only the newest waiting message of each topic."""

    def deliver(self, mailbox, message):
        mailbox.replace(message)
