function countSegments(s) {
  const parts = s.split(' ');
  let count = 0;
  for (const part of parts) {
    if (part !== '') {  // spaces side by side or at an end leave empty parts
      count++;
    }
  }
  return count;
}
