function baseNeg2(n) {
  let tried = 0;
  while (true) {
    const text = tried.toString(2);
    let value = 0;
    let place = 1;
    for (let i = text.length - 1; i >= 0; i--) {
      if (text[i] === "1") value += place;
      place *= -2;
    }
    if (value === n) return text;
    tried++;
  }
}
