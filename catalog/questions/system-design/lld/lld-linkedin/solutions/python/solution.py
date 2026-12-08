from community import Community


class Network:
    """The class the tests call. It only passes calls along to the community."""

    def __init__(self):
        self.community = Community()

    def join(self, member):
        return self.community.join(member)

    def send_request(self, sender, receiver):
        return self.community.send_request(sender, receiver)

    def pending(self, member):
        return self.community.pending(member)

    def accept(self, member, sender):
        return self.community.accept(member, sender)

    def decline(self, member, sender):
        return self.community.decline(member, sender)

    def are_connected(self, first, second):
        return self.community.are_connected(first, second)

    def connections(self, member):
        return self.community.connections(member)

    def disconnect(self, first, second):
        return self.community.disconnect(first, second)

    def add_skill(self, member, skill):
        return self.community.add_skill(member, skill)

    def skills(self, member):
        return self.community.skills(member)

    def remove_skill(self, member, skill):
        return self.community.remove_skill(member, skill)

    def endorse(self, endorser, member, skill):
        return self.community.endorse(endorser, member, skill)

    def endorsement_count(self, member, skill):
        return self.community.endorsement_count(member, skill)

    def endorsers(self, member, skill):
        return self.community.endorsers(member, skill)

    def set_visibility(self, member, level):
        return self.community.set_visibility(member, level)

    def can_view(self, viewer, member):
        return self.community.can_view(viewer, member)

    def visible_skills(self, viewer, member):
        return self.community.visible_skills(viewer, member)
