function kItemsWithMaximumSum(numOnes, numZeros, numNegOnes, k) {
  const onesTaken = Math.min(k, numOnes);
  const negTaken = Math.max(0, k - numOnes - numZeros);
  return onesTaken - negTaken;
}
