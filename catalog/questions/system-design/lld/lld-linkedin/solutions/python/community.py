from members import Member
from relationships import Relationships
from visibility import named


class Community:
    """Owns the members and decides every rule, so each one is written once."""

    def __init__(self):
        self.members = {}
        self.relationships = Relationships()

    def join(self, name):
        if not name or name in self.members:
            return False
        self.members[name] = Member(name)
        return True

    def send_request(self, sender, receiver):
        if sender not in self.members or receiver not in self.members or sender == receiver:
            return False
        if self.relationships.connected(sender, receiver) or self.relationships.is_waiting(sender, receiver):
            return False
        self.relationships.request(sender, receiver)
        return True

    def pending(self, name):
        return self.relationships.pending_for(name)

    def accept(self, name, sender):
        if not self.relationships.take(name, sender):
            return False
        self.relationships.connect(name, sender)
        return True

    def decline(self, name, sender):
        return self.relationships.take(name, sender)

    def are_connected(self, first, second):
        return self.relationships.connected(first, second)

    def connections(self, name):
        return self.relationships.friends_of(name)

    def disconnect(self, first, second):
        return self.relationships.disconnect(first, second)

    def add_skill(self, name, skill):
        member = self.members.get(name)
        return member is not None and member.profile.add_skill(skill)

    def skills(self, name):
        member = self.members.get(name)
        return [] if member is None else list(member.profile.skills)

    def remove_skill(self, name, skill):
        member = self.members.get(name)
        return member is not None and member.profile.remove_skill(skill)

    def endorse(self, endorser, name, skill):
        owner = self.members.get(name)
        if owner is None or endorser not in self.members or endorser == name:
            return False
        if not self.relationships.connected(endorser, name) or not owner.profile.has_skill(skill):
            return False
        return owner.profile.endorsements.add(skill, endorser)

    def endorsement_count(self, name, skill):
        member = self.members.get(name)
        return 0 if member is None else member.profile.endorsements.count(skill)

    def endorsers(self, name, skill):
        member = self.members.get(name)
        return [] if member is None else member.profile.endorsements.endorsers(skill)

    def set_visibility(self, name, level):
        member = self.members.get(name)
        rule = named(level)
        if member is None or rule is None:
            return False
        member.visibility = rule
        return True

    def can_view(self, viewer, name):
        owner = self.members.get(name)
        if owner is None or viewer not in self.members:
            return False
        if viewer == name:
            return True
        return owner.visibility.allows(viewer, name, self.relationships)

    def visible_skills(self, viewer, name):
        return self.skills(name) if self.can_view(viewer, name) else []
