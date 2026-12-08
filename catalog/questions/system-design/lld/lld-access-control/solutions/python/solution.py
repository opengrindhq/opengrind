from decider import Decider
from roles import RoleGraph
from rules import RuleSet


class AccessControl:
    """The class the tests call. It only passes calls along to the parts behind it."""

    def __init__(self):
        self.roles = RoleGraph()
        self.rules = RuleSet()
        self.decider = Decider(self.roles, self.rules)

    def add_role(self, name):
        return self.roles.add_role(name)

    def grant(self, role, resource, action):
        return self.roles.grant(role, resource, action)

    def assign(self, user, role):
        return self.roles.assign(user, role)

    def unassign(self, user, role):
        return self.roles.unassign(user, role)

    def check(self, user, resource, action):
        return self._allowed(self.decider.decide(user, resource, action, 0))

    def add_parent(self, role, parent):
        return self.roles.add_parent(role, parent)

    def effective_roles(self, user):
        return self.roles.effective_roles(user)

    def set_owner(self, resource, user):
        return self.decider.set_owner(resource, user)

    def add_rule(self, rule_id, effect, kind, resource, action, lo, hi):
        return self.rules.add(rule_id, effect, kind, resource, action, lo, hi)

    def remove_rule(self, rule_id):
        return self.rules.remove(rule_id)

    def check_at(self, user, resource, action, at):
        return self._allowed(self.decider.decide(user, resource, action, at))

    def why(self, user, resource, action, at):
        return self.decider.decide(user, resource, action, at)

    def revoke(self, role, resource, action):
        return self.roles.revoke(role, resource, action)

    def remove_parent(self, role, parent):
        return self.roles.remove_parent(role, parent)

    def remove_role(self, name):
        return self.roles.remove_role(name)

    @staticmethod
    def _allowed(decision):
        return decision.startswith("allow")
