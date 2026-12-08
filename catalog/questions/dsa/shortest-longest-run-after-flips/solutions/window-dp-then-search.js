// Fewest flips so that every run in the result is at most `limit` long.
function flipsForLimit(s, limit) {
  const n = s.length;
  // mis[v][k]: how many of the first k characters differ from v.
  const mis = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
  for (let k = 0; k < n; k++) {
    mis[0][k + 1] = mis[0][k] + (s[k] === "1" ? 1 : 0);
    mis[1][k + 1] = mis[1][k] + (s[k] === "0" ? 1 : 0);
  }
  // dp[v][i]: fewest flips for the first i characters, when the last block has value v.
  const dp = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
  // key[v][a] = dp[1 - v][a] - mis[v][a], for a block that starts at a and has value v.
  const key = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
  // A sliding window of block starts for each value, kept as a queue of indices.
  const queue = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
  const head = [0, 0];
  const tail = [1, 1];
  for (let i = 1; i <= n; i++) {
    const a = i - 1;
    for (let v = 0; v < 2; v++) {
      if (a > 0) {
        key[v][a] = dp[1 - v][a] - mis[v][a];
        while (tail[v] > head[v] && key[v][queue[v][tail[v] - 1]] >= key[v][a]) {
          tail[v]--;
        }
        queue[v][tail[v]++] = a;
      }
      while (queue[v][head[v]] < i - limit) {
        head[v]++;
      }
      dp[v][i] = mis[v][i] + key[v][queue[v][head[v]]];
    }
  }
  return Math.min(dp[0][n], dp[1][n]);
}

function minLength(s, numOps) {
  // Fewer flips are needed as the limit grows, so binary search the smallest affordable limit.
  let lo = 1;
  let hi = s.length;
  while (lo < hi) {
    const mid = Math.floor((lo + hi) / 2);
    if (flipsForLimit(s, mid) <= numOps) {
      hi = mid;
    } else {
      lo = mid + 1;
    }
  }
  return lo;
}
