function minDeletionSize(strs) {
  let deleted = 0;
  for (let col = 0; col < strs[0].length; col++) {
    for (let row = 1; row < strs.length; row++) {
      const above = strs[row - 1][col];
      const letter = strs[row][col];
      if (letter < above) {
        deleted++;
        break;
      }
    }
  }
  return deleted;
}
