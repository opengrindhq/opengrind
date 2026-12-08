from models import Rule


class Flag:
    """One flag: its default and its rules in the order they were added."""

    def __init__(self, name, default_on):
        self.name = name
        self.default_on = default_on
        self.rules = []

    def evaluate(self, context):
        for rule in self.rules:
            if rule.matches(context):
                return rule.value
        return self.default_on

    def add_rule(self, rule):
        self.rules.append(rule)

    def clear_rules(self):
        self.rules.clear()


class FlagStore:
    """Owns the flags by name and turns an unknown flag into the safe answer."""

    def __init__(self):
        self.flags = {}

    def define(self, name, default_on):
        if not name or name in self.flags:
            return False
        self.flags[name] = Flag(name, default_on)
        return True

    def is_on(self, flag_name, context):
        flag = self.flags.get(flag_name)
        return flag is not None and flag.evaluate(context)

    def add_rule(self, flag_name, condition, value):
        flag = self.flags.get(flag_name)
        if flag is None or condition is None:
            return False
        flag.add_rule(Rule(condition, value))
        return True

    def clear_rules(self, flag_name):
        flag = self.flags.get(flag_name)
        if flag is None:
            return False
        flag.clear_rules()
        return True
