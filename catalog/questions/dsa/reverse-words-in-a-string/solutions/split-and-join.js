function reverseWords(s) {
  const words = s.split(" ").filter((word) => word !== ""); // drop the empty pieces
  words.reverse();
  const out = words.join(" ");
  return out;
}
