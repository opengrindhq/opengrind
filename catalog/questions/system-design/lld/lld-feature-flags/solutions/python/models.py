class Rule:
    """A condition and the value given to a request that meets it."""

    def __init__(self, condition, value):
        self.condition = condition
        self.value = value

    def matches(self, context):
        return self.condition.test(context)


class Context:
    """What is known about one request: the user, the tenant and the details."""

    def __init__(self, user, tenant, attributes):
        self.user = user
        self.tenant = tenant
        self.attributes = attributes

    @staticmethod
    def of(user, tenant, pairs):
        """Details are key=value, split at the first equals sign. Entries without a key are ignored, and the last repeat wins."""
        attributes = {}
        for pair in pairs:
            key, sep, val = pair.partition("=")
            if sep and key:
                attributes[key] = val
        return Context(user, tenant, attributes)

    def attribute(self, key):
        """The detail with this key, or None if the request has none."""
        return self.attributes.get(key)
