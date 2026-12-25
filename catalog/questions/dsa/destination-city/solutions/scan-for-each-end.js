function destCity(paths) {
  for (const [, end] of paths) {
    let leaves = false; // does any path leave this city?
    for (const [start] of paths) {
      if (start === end) {
        leaves = true;
        break;
      }
    }
    if (!leaves) return end;
  }
  return "";
}
