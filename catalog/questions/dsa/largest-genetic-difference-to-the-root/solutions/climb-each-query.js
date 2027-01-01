function maxGeneticDifference(parents, queries) {
  const answers = [];
  for (const [node, val] of queries) {
    let best = 0;
    let climb = node;
    while (climb !== -1) {
      const p = climb;
      const diff = val ^ p;
      best = Math.max(best, diff);
      climb = parents[p];
    }
    answers.push(best);
  }
  return answers;
}
