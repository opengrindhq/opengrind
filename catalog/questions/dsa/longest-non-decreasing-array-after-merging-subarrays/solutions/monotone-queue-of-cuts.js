function longestNondecreasingLength(nums) {
  const n = nums.length;
  const prefix = new Array(n + 1).fill(0);
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
  const pieces = new Array(n + 1).fill(0);
  const last = new Array(n + 1).fill(0);
  const queue = [0];
  let head = 0;
  for (let i = 1; i <= n; i++) {
    while (queue.length - head >= 2 && prefix[queue[head + 1]] + last[queue[head + 1]] <= prefix[i]) {
      head++;
    }
    const j = queue[head];
    pieces[i] = pieces[j] + 1;
    last[i] = prefix[i] - prefix[j];
    const key = prefix[i] + last[i];
    while (queue.length > head && prefix[queue[queue.length - 1]] + last[queue[queue.length - 1]] >= key) {
      queue.pop();
    }
    queue.push(i);
  }
  return pieces[n];
}
