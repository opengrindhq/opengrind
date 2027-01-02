function findLonely(nums) {
  const lonely = [];
  for (const x of nums) {
    const below = x - 1;
    const above = x + 1;
    let copies = 0;
    let touching = 0;
    for (const other of nums) {
      if (other === x) {
        copies++;
      } else if (other === below || other === above) {
        touching++;
      }
    }
    if (copies === 1 && touching === 0) {
      lonely.push(x);
    }
  }
  return lonely;
}
