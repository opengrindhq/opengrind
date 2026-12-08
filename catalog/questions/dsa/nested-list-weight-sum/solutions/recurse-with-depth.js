function depthWeightedSum(nestedList) {
  const walk = (items, depth) => {
    let total = 0;
    for (const item of items) {
      total += item.isInteger() ? item.getInteger() * depth : walk(item.getList(), depth + 1);
    }
    return total;
  };
  return walk(nestedList, 1);
}
