function dominantGrade(grades) {
  const high = [];
  const low = [];
  for (const g of grades) {
    if (g <= 'C') {
      high.push(g);
    } else {
      low.push(g);
    }
  }
  const best = (pile) => pile.reduce((a, b) => (b < a ? b : a));
  if (high.length > low.length) return best(high);
  if (low.length > high.length) return best(low);
  return best([...grades]);
}
