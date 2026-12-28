function smallestMissingValueSubtree(parents, nums) {
  const n = parents.length;
  const children = Array.from({ length: n }, () => []);
  for (let child = 1; child < n; child++) children[parents[child]].push(child);

  const answers = new Array(n).fill(1);
  for (let person = 0; person < n; person++) {
    const collected = new Set();
    const stack = [person];
    while (stack.length > 0) {
      const member = stack.pop();
      collected.add(nums[member]);
      for (const below of children[member]) stack.push(below);
    }
    let missing = 1;
    while (collected.has(missing)) missing++;
    answers[person] = missing;
  }
  return answers;
}
