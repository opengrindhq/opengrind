function minMaxGame(nums) {
  let current = nums;
  while (current.length > 1) {
    const next = [];
    for (let i = 0; i < current.length / 2; i++) {
      const a = current[2 * i], b = current[2 * i + 1];
      next.push(i % 2 === 0 ? Math.min(a, b) : Math.max(a, b));
    }
    current = next;
  }
  return current[0];
}
