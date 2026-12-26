function maxKelements(nums, k) {
  const values = [...nums];
  let score = 0;
  for (let move = 0; move < k; move++) {
    let best = 0;
    for (let i = 1; i < values.length; i++) {
      if (values[i] > values[best]) best = i;
    }
    const largest = values[best];
    score += largest;
    const reduced = Math.floor((largest + 2) / 3); // a third, rounded up
    values[best] = reduced;
  }
  return score;
}
