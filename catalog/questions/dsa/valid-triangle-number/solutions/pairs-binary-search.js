// The first position whose length is target or more. It is the list's size when there is none.
function firstAtLeast(sides, target) {
  let low = 0, high = sides.length;
  while (low < high) {
    const middle = (low + high) >> 1;
    if (sides[middle] < target) {
      low = middle + 1;
    } else {
      high = middle;
    }
  }
  return low;
}

function triangleNumber(nums) {
  const sides = [...nums].sort((x, y) => x - y);
  const n = sides.length;
  let count = 0;
  for (let j = 0; j < n; j++) {
    for (let i = 0; i < j; i++) {
      const total = sides[i] + sides[j];
      const end = firstAtLeast(sides, total);
      const found = Math.max(0, end - (j + 1));
      count += found;
    }
  }
  return count;
}
