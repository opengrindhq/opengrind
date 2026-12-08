DAY = 1440  # minutes in a day


class QuietHours:
    """The minutes of each day when a user must not be interrupted."""

    def __init__(self, start=0, end=0):
        self.start = start
        self.end = end

    def covers(self, at):
        minute = at % DAY
        if self.start < self.end:
            return self.start <= minute < self.end
        if self.start > self.end:
            return minute >= self.start or minute < self.end
        return False


class Preferences:
    """One user's choices: which channels are on, and when to stay quiet."""

    def __init__(self):
        self.channels_on = {"email"}
        self.quiet = QuietHours()

    def turn(self, channel, on):
        if on:
            self.channels_on.add(channel.name)
        else:
            self.channels_on.discard(channel.name)

    def wants(self, channel):
        return channel.name in self.channels_on

    def holds(self, channel, at):
        return channel.interrupts and self.quiet.covers(at)


class Recipients:
    """Every user's preferences, by name."""

    def __init__(self):
        self.users = {}

    def add(self, user):
        if not user or user in self.users:
            return False
        self.users[user] = Preferences()
        return True

    def get(self, user):
        return self.users.get(user)

    def set_channel(self, user, channel, on):
        preferences = self.users.get(user)
        if preferences is None or channel is None:
            return False
        preferences.turn(channel, on)
        return True

    def set_quiet(self, user, start, end):
        preferences = self.users.get(user)
        if preferences is None or not (0 <= start < DAY and 0 <= end < DAY):
            return False
        preferences.quiet = QuietHours(start, end)
        return True
