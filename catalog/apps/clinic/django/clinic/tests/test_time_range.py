from datetime import datetime

from django.test import SimpleTestCase

from clinic.util.time_range import TimeRange


def at(start, minutes):
    return TimeRange.of(datetime.fromisoformat(start), minutes)


class TimeRangeTest(SimpleTestCase):

    def test_ranges_that_meet_do_not_overlap(self):
        self.assertFalse(at("2027-03-16T09:00", 30).overlaps(at("2027-03-16T09:30", 30)))
        self.assertFalse(at("2027-03-16T09:30", 30).overlaps(at("2027-03-16T09:00", 30)))

    def test_ranges_that_share_a_minute_overlap(self):
        self.assertTrue(at("2027-03-16T09:00", 30).overlaps(at("2027-03-16T09:29", 30)))
        self.assertTrue(at("2027-03-16T09:00", 60).overlaps(at("2027-03-16T09:15", 15)))

    def test_contains_includes_both_ends(self):
        self.assertTrue(at("2027-03-16T09:00", 60).contains(at("2027-03-16T09:30", 30)))
        self.assertFalse(at("2027-03-16T09:00", 60).contains(at("2027-03-16T09:45", 30)))

    def test_an_empty_range_is_refused(self):
        with self.assertRaises(ValueError):
            at("2027-03-16T09:00", 0)
