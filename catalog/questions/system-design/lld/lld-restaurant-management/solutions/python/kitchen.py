class Kitchen:
    """Knows the menu, takes each order key once, and holds the tickets waiting at each station."""

    def __init__(self, floor):
        self.floor = floor
        self.menu = {}
        self.keys = set()
        self.queues = {}

    def add_item(self, item, station):
        if not item or not station or item in self.menu:
            return False
        self.menu[item] = station
        return True

    def send(self, table_name, key, items):
        table = self.floor.table(table_name)
        if table is None or table.party is None or not key or key in self.keys or not items:
            return []
        if any(item not in self.menu for item in items):
            return []
        by_station = {}
        for item in items:
            by_station.setdefault(self.menu[item], []).append(item)
        self.keys.add(key)
        for station, dishes in by_station.items():
            self.queues.setdefault(station, []).append(table_name + ": " + ", ".join(dishes))
        return list(by_station.keys())

    def queue(self, station):
        return list(self.queues.get(station, []))

    def complete(self, station):
        tickets = self.queues.get(station)
        return tickets.pop(0) if tickets else ""
