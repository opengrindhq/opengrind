function isStrobogrammatic(num) {
  const turn = { '0': '0', '1': '1', '6': '9', '8': '8', '9': '6' };
  const turned = [];
  for (let i = num.length - 1; i >= 0; i--) {
    const digit = num[i];
    const partner = turn[digit];
    if (partner === undefined) return false; // this digit can't be turned
    turned.push(partner);
  }
  return turned.join('') === num;
}
