function palindromePairs(words) {
  const out = [];
  for (let i = 0; i < words.length; i++) {
    for (let j = 0; j < words.length; j++) {
      if (i !== j) {
        const joined = words[i] + words[j];
        if (joined === [...joined].reverse().join('')) out.push([i, j]);
      }
    }
  }
  return out;
}
