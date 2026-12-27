function stoneGameVii(stones) {
  // The best gap for the player to move on stones[left..right], which add up to total.
  function best(left, right, total) {
    if (left === right) return 0;
    // A turn scores what is left after it. Then the other player moves first on that.
    const scoreLeft = total - stones[left];
    const afterLeft = best(left + 1, right, scoreLeft);
    const takeLeft = scoreLeft - afterLeft;
    const scoreRight = total - stones[right];
    const afterRight = best(left, right - 1, scoreRight);
    const takeRight = scoreRight - afterRight;
    const gap = Math.max(takeLeft, takeRight);
    return gap;
  }

  return best(0, stones.length - 1, stones.reduce((sum, stone) => sum + stone, 0));
}
