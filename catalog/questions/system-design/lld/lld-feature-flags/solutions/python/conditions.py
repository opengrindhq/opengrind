class Bucketer:
    """Turns a flag and a user into a fixed bucket from 0 to 99."""

    MOD = 1_000_000_007

    @staticmethod
    def bucket(flag, user):
        # UTF-16 units, so the number matches the Java reference for every character.
        data = (flag + "/" + user).encode("utf-16-le", "surrogatepass")
        h = 0
        for i in range(0, len(data), 2):
            h = (h * 131 + data[i] + data[i + 1] * 256) % Bucketer.MOD
        return h % 100


class UserIs:
    """Meets the request of one exact user."""

    def __init__(self, user):
        self.user = user

    @staticmethod
    def of(user):
        return None if not user else UserIs(user)

    def test(self, context):
        return context.user == self.user


class TenantIs:
    """Meets the requests of one exact tenant."""

    def __init__(self, tenant):
        self.tenant = tenant

    @staticmethod
    def of(tenant):
        return None if not tenant else TenantIs(tenant)

    def test(self, context):
        return context.tenant == self.tenant


class InRollout:
    """Meets the users whose bucket for this flag is below the percent."""

    def __init__(self, flag, percent):
        self.flag = flag
        self.percent = percent

    @staticmethod
    def of(flag, percent):
        return None if percent < 0 or percent > 100 else InRollout(flag, percent)

    def test(self, context):
        return context.user != "" and Bucketer.bucket(self.flag, context.user) < self.percent


class HasAttribute:
    """Meets the requests that carry one exact detail."""

    def __init__(self, key, value):
        self.key = key
        self.value = value

    @staticmethod
    def of(key, value):
        return None if not key or not value else HasAttribute(key, value)

    def test(self, context):
        return context.attribute(self.key) == self.value
