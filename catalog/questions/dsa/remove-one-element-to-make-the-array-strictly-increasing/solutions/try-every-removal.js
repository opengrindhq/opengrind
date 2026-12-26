function canBeIncreasing(nums) {
  for (let skip = 0; skip < nums.length; skip++) {
    const rest = nums.slice(0, skip).concat(nums.slice(skip + 1));
    if (strictlyIncreasing(rest)) {
      return true;
    }
  }
  return false;
}

function strictlyIncreasing(rest) {
  for (let j = 1; j < rest.length; j++) {
    if (rest[j - 1] >= rest[j]) {
      return false;
    }
  }
  return true;
}
