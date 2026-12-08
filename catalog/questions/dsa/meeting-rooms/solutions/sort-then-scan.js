function canAttendAllMeetings(intervals) {
  const ordered = [...intervals].sort((a, b) => a[0] - b[0]);
  for (let i = 1; i < ordered.length; i++) {
    if (ordered[i][0] < ordered[i - 1][1]) return false;
  }
  return true;
}
