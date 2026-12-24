function minCameraCover(root) {
  const nodes = [], around = new Map();
  const stack = [[root, null]];
  while (stack.length > 0) {
    const [node, parent] = stack.pop();
    nodes.push(node);
    // A camera on any of these nodes watches this one.
    around.set(node, [node, parent, node.left, node.right].filter((n) => n));
    for (const child of [node.left, node.right]) {
      if (child) {
        stack.push([child, node]);
      }
    }
  }
  for (let k = 0; k <= nodes.length; k++) {
    // The places in nodes of the k cameras, in increasing order.
    let cameras = Array.from({ length: k }, (_, i) => i);
    while (cameras !== null) {
      const chosen = new Set(cameras.map((i) => nodes[i]));
      // The first node that no camera watches, if there is one.
      const bare = nodes.find((n) => !around.get(n).some((w) => chosen.has(w)));
      if (bare === undefined) {
        return k;
      }
      cameras = nextSet(cameras, nodes.length);
    }
  }
  return nodes.length;
}

// The next set of the same size, or null after the last one.
function nextSet(cameras, n) {
  const k = cameras.length;
  let i = k - 1;
  while (i >= 0 && cameras[i] === n - k + i) {
    i--;
  }
  if (i < 0) {
    return null;
  }
  cameras[i]++;
  for (let j = i + 1; j < k; j++) {
    cameras[j] = cameras[j - 1] + 1;
  }
  return cameras;
}
