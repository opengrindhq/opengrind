function countWords(s) {
  const words = s.split(" ").filter((piece) => piece !== ""); // runs of spaces leave empty pieces
  const answer = [];
  for (let i = 0; i < words.length; i++) {
    const word = words[i];
    let count = 0;
    for (const other of words) {
      if (other === word) count++;
    }
    if (words.indexOf(word) === i) answer.push(`${word} ${count}`);
  }
  return answer;
}
