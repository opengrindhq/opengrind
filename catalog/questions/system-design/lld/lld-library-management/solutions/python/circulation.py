from models import Copy, Item, Member
from terms import terms_for

MAX_LOANS = 3
MAX_COPIES = 50


class Circulation:
    """All the lending rules in one place: who holds which copy, who waits, and what is owed."""

    def __init__(self):
        self.items = {}
        self.members = {}
        self.copies = {}

    def add_item(self, title, kind, count):
        terms = terms_for(kind)
        if not title or terms is None or count < 1 or count > MAX_COPIES:
            return None
        item = Item(f"I-{len(self.items) + 1}", title, terms)
        for number in range(1, count + 1):
            copy = Copy(f"{item.id}/{number}", item)
            item.copies.append(copy)
            self.copies[copy.id] = copy
        self.items[item.id] = item
        return item

    def add_member(self, name):
        if not name:
            return None
        member = Member(f"M-{len(self.members) + 1}", name)
        self.members[member.id] = member
        return member

    def checkout(self, member_id, item_id, at):
        member = self.members.get(member_id)
        item = self.items.get(item_id)
        if member is None or item is None or len(member.loans) >= MAX_LOANS or self._holds(member, item):
            return None
        copy = self._held_copy(member, item)
        if copy is None:
            copy = next((c for c in item.copies if c.borrower is None and c.held_for is None), None)
        if copy is None:
            return None
        copy.held_for = None
        copy.borrower = member
        copy.due = at + item.terms.days
        member.loans.append(copy)
        return copy

    def return_copy(self, copy_id, at):
        copy = self.copies.get(copy_id)
        if copy is None or copy.borrower is None:
            return None
        member = copy.borrower
        member.owed += copy.item.terms.fine(at - copy.due)
        member.loans.remove(copy)
        copy.borrower = None
        copy.due = 0
        self._release(copy)
        return member

    def available(self, item_id):
        item = self.items.get(item_id)
        if item is None:
            return 0
        return sum(1 for c in item.copies if c.borrower is None and c.held_for is None)

    def loans_of(self, member_id):
        member = self.members.get(member_id)
        return [] if member is None else [c.id for c in member.loans]

    def due_date(self, copy_id):
        copy = self.copies.get(copy_id)
        return -1 if copy is None or copy.borrower is None else copy.due

    def fine(self, copy_id, at):
        copy = self.copies.get(copy_id)
        if copy is None or copy.borrower is None:
            return -1
        return copy.item.terms.fine(at - copy.due)

    def owed(self, member_id):
        member = self.members.get(member_id)
        return 0 if member is None else member.owed

    def pay(self, member_id, cents):
        member = self.members.get(member_id)
        if member is None or cents <= 0:
            return -1
        member.owed -= min(cents, member.owed)
        return member.owed

    def reserve(self, member_id, item_id):
        member = self.members.get(member_id)
        item = self.items.get(item_id)
        if member is None or item is None or self.available(item_id) > 0:
            return 0
        if self._holds(member, item) or member in item.queue or self._held_copy(member, item) is not None:
            return 0
        item.queue.append(member)
        return len(item.queue)

    def cancel_reservation(self, member_id, item_id):
        member = self.members.get(member_id)
        item = self.items.get(item_id)
        if member is None or item is None:
            return False
        if member in item.queue:
            item.queue.remove(member)
            return True
        copy = self._held_copy(member, item)
        if copy is None:
            return False
        self._release(copy)
        return True

    def held_for(self, member_id):
        member = self.members.get(member_id)
        if member is None:
            return []
        return [c.id for item in self.items.values() for c in item.copies if c.borrower is None and c.held_for is member]

    def queue_length(self, item_id):
        item = self.items.get(item_id)
        return 0 if item is None else len(item.queue)

    def _holds(self, member, item):
        return any(c.item is item for c in member.loans)

    def _held_copy(self, member, item):
        return next((c for c in item.copies if c.borrower is None and c.held_for is member), None)

    def _release(self, copy):
        queue = copy.item.queue
        copy.held_for = queue.pop(0) if queue else None
