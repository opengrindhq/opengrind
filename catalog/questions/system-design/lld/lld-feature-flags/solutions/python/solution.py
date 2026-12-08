from conditions import HasAttribute, InRollout, TenantIs, UserIs
from flags import FlagStore
from models import Context


class FeatureFlags:
    """The class the tests call. It only passes calls along and builds the context and conditions each call needs."""

    def __init__(self):
        self.store = FlagStore()

    def define_flag(self, flag, default_on):
        return self.store.define(flag, default_on)

    def is_on(self, flag, user, tenant):
        return self.store.is_on(flag, Context.of(user, tenant, []))

    def add_user_rule(self, flag, user, value):
        return self.store.add_rule(flag, UserIs.of(user), value)

    def add_tenant_rule(self, flag, tenant, value):
        return self.store.add_rule(flag, TenantIs.of(tenant), value)

    def clear_rules(self, flag):
        return self.store.clear_rules(flag)

    def add_percent_rule(self, flag, percent, value):
        return self.store.add_rule(flag, InRollout.of(flag, percent), value)

    def add_attr_rule(self, flag, key, attr_value, value):
        return self.store.add_rule(flag, HasAttribute.of(key, attr_value), value)

    def is_on_with(self, flag, user, tenant, attrs):
        return self.store.is_on(flag, Context.of(user, tenant, attrs))
