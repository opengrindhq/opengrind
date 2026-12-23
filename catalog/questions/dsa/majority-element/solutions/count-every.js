function majorityElement(nums) {
  const half = Math.floor(nums.length / 2);
  for (const value of nums) {
    let count = 0;
    for (const other of nums) {
      if (other === value) count++;
    }
    if (count > half) return value;
  }
}
