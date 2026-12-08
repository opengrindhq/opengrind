from models import Driver


class Fleet:
    """Every driver by name, in the order they joined."""

    def __init__(self):
        self.drivers = {}

    def add(self, name, x, y):
        if not name:
            return False
        driver = self.drivers.get(name)
        if driver is None:
            self.drivers[name] = Driver(name, x, y)
            return True
        if driver.online:
            return False
        driver.online = True
        driver.x, driver.y = x, y
        return True

    def go_offline(self, name):
        driver = self.drivers.get(name)
        if driver is None or not driver.is_free():
            return False
        driver.online = False
        return True

    def move(self, name, x, y):
        driver = self.drivers.get(name)
        if driver is None or not driver.online:
            return False
        driver.move_to(x, y)
        return True

    def available(self):
        return [driver for driver in self.drivers.values() if driver.is_free()]
