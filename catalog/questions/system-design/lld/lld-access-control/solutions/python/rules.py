class OwnerOnly:
    """Holds when the resource has an owner and the owner is the one asking."""

    def holds(self, request):
        return request.owner != "" and request.owner == request.user


class DuringHours:
    """Holds when the minute of the day is in a window that may wrap past midnight."""

    def __init__(self, start, end):
        self.start = start
        self.end = end

    def holds(self, request):
        minute = request.at % 1440
        if self.start <= self.end:
            return self.start <= minute < self.end
        return minute >= self.start or minute < self.end


class Rule:
    """One allow or deny, for a resource and action pattern, with a condition."""

    def __init__(self, rule_id, allow, resource, action, condition):
        self.id = rule_id
        self.allow = allow
        self.resource = resource
        self.action = action
        self.condition = condition

    def applies(self, request):
        return (self.resource in ("*", request.resource)
                and self.action in ("*", request.action)
                and self.condition.holds(request))


class RuleSet:
    """The rules by id, and the one place that makes a rule from its kind."""

    def __init__(self):
        self.rules = {}

    def add(self, rule_id, effect, kind, resource, action, lo, hi):
        if not rule_id or rule_id in self.rules or effect not in ("allow", "deny") or not resource or not action:
            return False
        if kind == "owner":
            condition = OwnerOnly()
        elif kind == "hours":
            if not (0 <= lo <= 1440 and 0 <= hi <= 1440):
                return False
            condition = DuringHours(lo, hi)
        else:
            return False
        self.rules[rule_id] = Rule(rule_id, effect == "allow", resource, action, condition)
        return True

    def remove(self, rule_id):
        return self.rules.pop(rule_id, None) is not None

    def applicable(self, request):
        return [self.rules[i] for i in sorted(self.rules) if self.rules[i].applies(request)]
