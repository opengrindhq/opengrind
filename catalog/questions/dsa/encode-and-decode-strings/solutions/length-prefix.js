class Codec {
  encode(strs) {
    let s = "";
    for (const word of strs) {
      const header = `${word.length}:`; // the length, and a colon where its digits end
      const start = s.length; // where this header goes
      s += header + word;
    }
    return s;
  }

  decode(s) {
    const out = [];
    let i = 0;
    while (i < s.length) {
      const j = s.indexOf(":", i); // the first colon from i ends the length
      const digits = s.slice(i, j);
      const n = Number(digits);
      const word = s.slice(j + 1, j + 1 + n); // n characters, taken whole: never searched
      out.push(word);
      i = j + 1 + n;
    }
    return out;
  }
}
