function minOperations(nums, k) {
  let operations = 0;
  for (let bit = 0; bit < 20; bit++) {
    let ones = 0;
    for (const x of nums) ones += (x >> bit) & 1;
    if (ones % 2 !== ((k >> bit) & 1)) operations++;
  }
  return operations;
}
