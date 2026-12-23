function removeDuplicates(s, k) {
  const alphabet = 'abcdefghijklmnopqrstuvwxyz';
  while (true) {
    let found = false;
    for (const c of alphabet) {
      const idx = s.indexOf(c.repeat(k));
      if (idx !== -1) {
        s = s.slice(0, idx) + s.slice(idx + k);
        found = true;
        break;
      }
    }
    if (!found) return s;
  }
}
