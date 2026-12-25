function minDeletionSize(strs) {
  let deleted = 0;
  for (let col = 0; col < strs[0].length; col++) {
    const column = strs.map((word) => word[col]).join("");
    const inOrder = [...column].sort().join("");
    if (column !== inOrder) {
      deleted++;
    }
  }
  return deleted;
}
