from models import Permission, Role


class RoleGraph:
    """Roles, their parents and grants, and which user holds which role."""

    def __init__(self):
        self.roles = {}
        self.assigned = {}
        self.cache = {}

    def add_role(self, name):
        if not name or name in self.roles:
            return False
        self.roles[name] = Role(name)
        return True

    def grant(self, role, resource, action):
        found = self.roles.get(role)
        if found is None or not resource or not action:
            return False
        permission = Permission(resource, action)
        if permission in found.grants:
            return False
        found.grants.add(permission)
        self.cache.clear()
        return True

    def revoke(self, role, resource, action):
        found = self.roles.get(role)
        permission = Permission(resource, action)
        if found is None or permission not in found.grants:
            return False
        found.grants.remove(permission)
        self.cache.clear()
        return True

    def assign(self, user, role):
        if not user or role not in self.roles:
            return False
        held = self.assigned.setdefault(user, set())
        if role in held:
            return False
        held.add(role)
        return True

    def unassign(self, user, role):
        held = self.assigned.get(user)
        if held is None or role not in held:
            return False
        held.remove(role)
        return True

    def add_parent(self, role, parent):
        child, above = self.roles.get(role), self.roles.get(parent)
        if child is None or above is None or role == parent:
            return False
        if role in self.reach(parent) or parent in child.parents:
            return False
        child.parents.add(parent)
        self.cache.clear()
        return True

    def remove_parent(self, role, parent):
        child = self.roles.get(role)
        if child is None or parent not in child.parents:
            return False
        child.parents.remove(parent)
        self.cache.clear()
        return True

    def remove_role(self, name):
        if name not in self.roles:
            return False
        del self.roles[name]
        for role in self.roles.values():
            role.parents.discard(name)
        for held in self.assigned.values():
            held.discard(name)
        self.cache.clear()
        return True

    def effective_roles(self, user):
        found = set()
        for role in self.assigned.get(user, ()):
            found |= self.reach(role)
        return sorted(found)

    def allows(self, user, resource, action):
        for role in self.assigned.get(user, ()):
            if any(p.matches(resource, action) for p in self.permissions_of(role)):
                return True
        return False

    def reach(self, role):
        """The role and every role above it."""
        seen = set()
        stack = [role]
        while stack:
            name = stack.pop()
            if name in seen or name not in self.roles:
                continue
            seen.add(name)
            stack.extend(self.roles[name].parents)
        return seen

    def permissions_of(self, role):
        if role not in self.cache:
            everything = set()
            for name in self.reach(role):
                everything |= self.roles[name].grants
            self.cache[role] = everything
        return self.cache[role]
