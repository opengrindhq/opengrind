"""The scheduling service: everyone's calendar, and the questions people ask of them."""
from . import finder
from .clock import format_slot, format_time, parse_time
from .exports import read_export
from .person import Person


class Scheduler:
    def __init__(self):
        self._people = {}  # name -> Person; names are compared exactly

    def set_hours(self, person, start, end):
        """Sets when a person works each day, as 'HH:MM' times. The default is 09:00 to 17:00."""
        self._person(person).set_hours(start, end)

    def add_busy(self, person, start, end):
        """Marks a person busy from start up to end, as 'YYYY-MM-DD HH:MM' times."""
        self._person(person).add_busy(parse_time(start), parse_time(end))

    def add_calendar(self, person, text):
        """Marks a person busy for every line of a calendar export, and returns how many busy times it read, counting any it ignores."""
        times = read_export(text)
        target = self._person(person)
        for start, end in times:
            target.add_busy(start, end)
        return len(times)

    def earliest(self, people, minutes, after, before):
        """When the earliest meeting of this many minutes that everyone can make starts, or '' if none fits."""
        lo, hi = parse_time(after), parse_time(before)
        if minutes <= 0 or lo >= hi or not people:
            return ""
        start = finder.earliest(self._group(people), minutes, lo, hi)
        return "" if start is None else format_time(start)

    def earliest_quorum(self, people, need, minutes, after, before):
        """When the earliest meeting of this many minutes that at least `need` of the people can make starts, or ''."""
        lo, hi = parse_time(after), parse_time(before)
        if minutes <= 0 or need <= 0 or lo >= hi:
            return ""
        start = finder.earliest_quorum(self._group(people), need, minutes, lo, hi)
        return "" if start is None else format_time(start)

    def free_slots(self, people, after, before):
        """Every stretch between after and before when everyone is working and not busy."""
        lo, hi = parse_time(after), parse_time(before)
        if lo >= hi or not people:
            return []
        return [format_slot(start, end) for start, end in finder.group_free(self._group(people), lo, hi)]

    def _person(self, name):
        person = self._people.get(name)
        if person is None:
            person = self._people[name] = Person(name)
        return person

    def _group(self, names):
        """The people named, each once. Someone never mentioned before works the default hours and is never busy."""
        group, seen = [], set()
        for name in names:
            if name not in seen:
                seen.add(name)
                group.append(self._people.get(name) or Person(name))
        return group
