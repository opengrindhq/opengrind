from visibility import named


class Endorsements:
    """Who endorsed which skill. Kept apart from the skills, so each can change alone."""

    def __init__(self):
        self.by_skill = {}

    def add(self, skill, endorser):
        names = self.by_skill.setdefault(skill, [])
        if endorser in names:
            return False
        names.append(endorser)
        return True

    def count(self, skill):
        return len(self.by_skill.get(skill, []))

    def endorsers(self, skill):
        return sorted(self.by_skill.get(skill, []))

    def clear(self, skill):
        self.by_skill.pop(skill, None)


class Profile:
    """A member's skills, in the order they were added, and the endorsements of them."""

    def __init__(self):
        self.skills = []
        self.endorsements = Endorsements()

    def add_skill(self, skill):
        if not skill or skill in self.skills:
            return False
        self.skills.append(skill)
        return True

    def remove_skill(self, skill):
        if skill not in self.skills:
            return False
        self.skills.remove(skill)
        self.endorsements.clear(skill)
        return True

    def has_skill(self, skill):
        return skill in self.skills


class Member:
    """One member: a name, a profile, and the rule for who may look at it."""

    def __init__(self, name):
        self.name = name
        self.profile = Profile()
        self.visibility = named("public")
