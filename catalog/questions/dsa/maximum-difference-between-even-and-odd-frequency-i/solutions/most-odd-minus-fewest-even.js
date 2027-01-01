function maxDifference(s) {
  const counts = new Array(26).fill(0);
  for (const letter of s) counts[letter.charCodeAt(0) - 97] += 1;
  let mostOdd = 0; // 0 means none kept yet
  let fewestEven = 0;
  for (const count of counts) {
    if (count === 0) continue; // this letter isn't in s
    if (count % 2 === 1) {
      if (count > mostOdd) mostOdd = count;
    } else if (fewestEven === 0 || count < fewestEven) {
      fewestEven = count;
    }
  }
  return mostOdd - fewestEven;
}
