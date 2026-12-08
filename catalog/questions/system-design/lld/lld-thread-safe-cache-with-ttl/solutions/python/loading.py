import threading

from models import Flight


class LoadCoordinator:
    """Keeps one load in flight for each key, with the threads waiting for it in arrival order."""

    def __init__(self, store):
        self.store = store
        self.flights = {}
        self.lock = threading.Lock()

    def begin(self, key, thread, now):
        if not key or not thread:
            return ''
        with self.lock:
            if self.store.get(key, now):
                return 'hit'
            flight = self.flights.get(key)
            if flight is None:
                self.flights[key] = Flight(thread)
                return 'load'
            if flight.loader == thread:
                return 'load'
            if thread not in flight.waiters:
                flight.waiters.append(thread)
            return 'wait'

    def finish(self, key, thread, value, now):
        with self.lock:
            flight = self.flights.get(key)
            if flight is None or flight.loader != thread or not value:
                return []
            self.store.put(key, value, now)
            del self.flights[key]
            return list(flight.waiters)

    def fail(self, key, thread):
        with self.lock:
            flight = self.flights.get(key)
            if flight is None or flight.loader != thread:
                return []
            del self.flights[key]
            return list(flight.waiters)

    def waiting(self, key):
        with self.lock:
            flight = self.flights.get(key)
            return [] if flight is None else list(flight.waiters)

    def loader(self, key):
        with self.lock:
            flight = self.flights.get(key)
            return '' if flight is None else flight.loader
