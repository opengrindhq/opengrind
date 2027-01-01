function distinctIntegers(n) {
  const board = new Set([n]);
  const pending = [n];
  while (pending.length > 0) {
    const x = pending.pop();
    const remainders = [];
    for (let i = 1; i <= n; i++) remainders.push(x % i);
    const added = [];
    for (let i = 1; i <= n; i++) {
      if (remainders[i - 1] === 1 && !board.has(i)) added.push(i);
    }
    for (const i of added) {
      board.add(i);
      pending.push(i);
    }
  }
  return board.size;
}
