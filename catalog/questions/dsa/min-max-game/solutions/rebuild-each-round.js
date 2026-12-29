function minMaxGame(nums) {
  let kept = nums;
  while (kept.length > 1) {
    const current = kept;
    kept = [];
    const pairs = current.length / 2;
    for (let i = 0; i < pairs; i++) {
      const left = current[2 * i], right = current[2 * i + 1];
      const parity = i % 2;
      kept.push(parity === 0 ? Math.min(left, right) : Math.max(left, right));
    }
  }
  return kept[0];
}
