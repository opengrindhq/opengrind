function canAttendAllMeetings(intervals) {
  for (let i = 0; i < intervals.length; i++) {
    for (let j = i + 1; j < intervals.length; j++) {
      const a = intervals[i], b = intervals[j];
      // Both meetings are running from the later start to the earlier end, if that stretch is not empty.
      const later_start = Math.max(a[0], b[0]);
      const earlier_end = Math.min(a[1], b[1]);
      if (later_start < earlier_end) return false;
    }
  }
  return true;
}
