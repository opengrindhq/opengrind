function maxOperations(nums, k) {
  const remaining = [...nums];
  let operations = 0;
  let found = true;
  while (found) {
    found = false;
    for (let i = 0; i < remaining.length && !found; i++) {
      const first = remaining[i];
      for (let j = i + 1; j < remaining.length; j++) {
        const second = remaining[j];
        if (first + second === k) {
          // Remove the later index first, so the earlier one keeps its place.
          remaining.splice(j, 1);
          remaining.splice(i, 1);
          operations++;
          found = true;
          break;
        }
      }
    }
  }
  return operations;
}
