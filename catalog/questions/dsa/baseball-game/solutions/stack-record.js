function calPoints(operations) {
  const scores = [];
  for (const op of operations) {
    if (op === "C") {
      scores.pop();
    } else if (op === "D") {
      scores.push(2 * scores[scores.length - 1]);
    } else if (op === "+") {
      scores.push(scores[scores.length - 1] + scores[scores.length - 2]);
    } else {
      scores.push(Number(op));
    }
  }
  return scores.reduce((a, b) => a + b, 0);
}
