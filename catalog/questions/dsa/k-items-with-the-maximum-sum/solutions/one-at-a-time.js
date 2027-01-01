function kItemsWithMaximumSum(numOnes, numZeros, numNegOnes, k) {
  let onesTaken = 0, zerosTaken = 0, negTaken = 0;
  let total = 0;
  for (let pick = 0; pick < k; pick++) {
    let number;
    // Pick the largest number still in the bag.
    if (onesTaken < numOnes) {
      number = 1;
      onesTaken++;
    } else if (zerosTaken < numZeros) {
      number = 0;
      zerosTaken++;
    } else {
      number = -1;
      negTaken++;
    }
    total += number;
  }
  return total;
}
