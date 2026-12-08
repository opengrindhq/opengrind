from models import Request


class Decider:
    """Settles every check in one fixed order: deny rules, role grants, allow rules, deny."""

    def __init__(self, roles, rules):
        self.roles = roles
        self.rules = rules
        self.owners = {}

    def set_owner(self, resource, user):
        if not resource or not user:
            return False
        self.owners[resource] = user
        return True

    def decide(self, user, resource, action, at):
        if not user or not resource or not action or at < 0:
            return "deny default"
        request = Request(user, resource, action, at, self.owners.get(resource, ""))
        hits = self.rules.applicable(request)
        for rule in hits:
            if not rule.allow:
                return "deny rule " + rule.id
        if self.roles.allows(user, resource, action):
            return "allow permission"
        if hits:
            return "allow rule " + hits[0].id
        return "deny default"
