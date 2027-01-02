function findTheArrayConcVal(nums) {
  const rest = [...nums];
  let total = 0;
  while (rest.length > 0) {
    const back = rest.length > 1 ? String(rest.pop()) : "";
    const front = String(rest.shift()); // every number behind it shifts one place
    const joined = front + back;
    total += Number(joined);
  }
  return total;
}
