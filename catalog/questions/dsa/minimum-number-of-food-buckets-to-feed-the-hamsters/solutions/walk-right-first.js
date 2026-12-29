function minimumBuckets(hamsters) {
  const n = hamsters.length;
  const food = new Array(n).fill(false);
  let count = 0;
  for (let i = 0; i < n; i++) {
    const fed = hamsters[i] === "H" && ((i > 0 && food[i - 1]) || (i + 1 < n && food[i + 1]));
    if (hamsters[i] !== "H" || fed) continue;
    // A hungry hamster takes a bucket on its right if it can; that spot may feed the next one too.
    let spot;
    if (i + 1 < n && hamsters[i + 1] === ".") {
      spot = i + 1;
    } else if (i > 0 && hamsters[i - 1] === ".") {
      spot = i - 1;
    } else {
      return -1;
    }
    food[spot] = true;
    count++;
  }
  return count;
}
