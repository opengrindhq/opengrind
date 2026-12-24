function minCameraCover(root) {
  let cameras = 0;

  // 0: not watched yet, so the parent must take a camera. 1: has a camera. 2: watched by a child's camera.
  const state = (node) => {
    if (!node) {
      return 2;
    }
    const left = state(node.left), right = state(node.right);
    let here;
    if (left === 0 || right === 0) {
      cameras++;
      here = 1;
    } else if (left === 1 || right === 1) {
      here = 2;
    } else {
      here = 0;
    }
    return here;
  };

  const top = state(root);
  // The root has no parent to take a camera for it.
  const total = top === 0 ? cameras + 1 : cameras;
  return total;
}
