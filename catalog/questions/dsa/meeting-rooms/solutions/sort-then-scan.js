function canAttendAllMeetings(intervals) {
  const ordered = [...intervals].sort((a, b) => a[0] - b[0]);
  for (let i = 1; i < ordered.length; i++) {
    const prev_end = ordered[i - 1][1];
    const start = ordered[i][0];
    if (start < prev_end) return false;
  }
  return true;
}
