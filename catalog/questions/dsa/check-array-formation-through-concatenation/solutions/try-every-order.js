function* orders(items) {
  if (items.length <= 1) {
    yield items;
    return;
  }
  for (let i = 0; i < items.length; i++) {
    const rest = items.slice(0, i).concat(items.slice(i + 1));
    for (const tail of orders(rest)) {
      yield [items[i]].concat(tail);
    }
  }
}

function canFormArray(arr, pieces) {
  for (const order of orders(pieces)) {
    const joined = [];
    for (const piece of order) {
      joined.push(...piece);
    }
    if (joined.length === arr.length && joined.every((v, at) => v === arr[at])) return true;
  }
  return false;
}
