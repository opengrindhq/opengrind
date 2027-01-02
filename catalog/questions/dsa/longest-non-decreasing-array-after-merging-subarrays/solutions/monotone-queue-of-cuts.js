function longestNondecreasingLength(nums) {
  const n = nums.length;
  const prefix = new Array(n + 1).fill(0); // prefix[i]: the sum of the first i numbers
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
  const blocks = new Array(n + 1).fill(0); // blocks[i]: the most blocks the first i numbers can form
  const last = new Array(n + 1).fill(0); // last[i]: the smallest last block that goes with it
  const ready = new Array(n + 1).fill(0); // ready[i]: a block may start at cut i once the total reaches this
  const queue = [0]; // cuts still worth using, their ready totals rising from front to back
  let head = 0;
  for (let i = 1; i <= n; i++) {
    const total = prefix[i];
    while (queue.length - head >= 2 && ready[queue[head + 1]] <= total) {
      head++; // a later cut is ready too, now and from here on
    }
    const cut = queue[head];
    blocks[i] = blocks[cut] + 1;
    last[i] = total - prefix[cut];
    ready[i] = total + last[i];
    while (queue.length > head && ready[queue[queue.length - 1]] >= ready[i]) {
      queue.pop(); // cut i is later, and ready no later
    }
    queue.push(i);
  }
  return blocks[n];
}
