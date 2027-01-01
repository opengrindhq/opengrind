function countDiPermutations(s) {
  const MOD = 1000000007;
  const n = s.length;

  // How many full permutations grow out of this arrangement of the numbers 0 to placed - 1.
  function grow(order) {
    const placed = order.length;
    if (placed === n + 1) return 1;
    const last = order[placed - 1];
    const letter = s[placed - 1];
    // A rise ranks above the last number; a fall takes its rank or lower.
    const low = letter === 'I' ? last + 1 : 0;
    const high = letter === 'I' ? placed : last;
    let total = 0;
    for (let rank = low; rank <= high; rank++) {
      // Make room: every number at this rank or higher moves up by one.
      const grown = order.map((v) => (v >= rank ? v + 1 : v));
      grown.push(rank);
      const found = grow(grown);
      const soFar = total + found;
      total = soFar;
    }
    return total % MOD;
  }

  const answer = grow([0]);
  return answer;
}
