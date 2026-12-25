function numEquivDominoPairs(dominoes) {
  let total = 0;
  for (let i = 0; i < dominoes.length - 1; i++) {
    for (let j = i + 1; j < dominoes.length; j++) {
      const [a, b] = dominoes[i];
      const [c, d] = dominoes[j];
      const as_written = a === c && b === d;
      const turned = a === d && b === c;
      const matches = as_written || turned;
      if (matches) {
        total += 1;
      }
    }
  }
  return total;
}
