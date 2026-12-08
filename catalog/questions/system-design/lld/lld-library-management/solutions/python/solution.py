from circulation import Circulation


class Library:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.circulation = Circulation()

    def add_item(self, title, kind, copies):
        item = self.circulation.add_item(title, kind, copies)
        return "" if item is None else item.id

    def add_member(self, name):
        member = self.circulation.add_member(name)
        return "" if member is None else member.id

    def checkout(self, member, item, at):
        copy = self.circulation.checkout(member, item, at)
        return "" if copy is None else copy.id

    def return_copy(self, copy, at):
        member = self.circulation.return_copy(copy, at)
        return "" if member is None else member.id

    def available(self, item):
        return self.circulation.available(item)

    def loans_of(self, member):
        return self.circulation.loans_of(member)

    def due_date(self, copy):
        return self.circulation.due_date(copy)

    def fine(self, copy, at):
        return self.circulation.fine(copy, at)

    def owed(self, member):
        return self.circulation.owed(member)

    def pay(self, member, cents):
        return self.circulation.pay(member, cents)

    def reserve(self, member, item):
        return self.circulation.reserve(member, item)

    def cancel_reservation(self, member, item):
        return self.circulation.cancel_reservation(member, item)

    def held_for(self, member):
        return self.circulation.held_for(member)

    def queue_length(self, item):
        return self.circulation.queue_length(item)
