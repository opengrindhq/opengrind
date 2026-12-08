function smallestMissingValueSubtree(parents, nums) {
  const n = parents.length;
  const answers = new Array(n).fill(1);
  const start = nums.indexOf(1);
  if (start === -1) return answers;

  const children = Array.from({ length: n }, () => []);
  for (let person = 1; person < n; person++) children[parents[person]].push(person);

  const collected = new Array(n + 2).fill(false);
  const mark = (value) => {
    if (value <= n + 1) collected[value] = true;
  };
  let missing = 1;
  let node = start;
  let cameFrom = -1;
  while (node !== -1) {
    mark(nums[node]);
    for (const other of children[node]) {
      if (other === cameFrom) continue;
      const stack = [other];
      while (stack.length > 0) {
        const person = stack.pop();
        mark(nums[person]);
        for (const below of children[person]) stack.push(below);
      }
    }
    while (collected[missing]) missing++;
    answers[node] = missing;
    cameFrom = node;
    node = parents[node];
  }
  return answers;
}
