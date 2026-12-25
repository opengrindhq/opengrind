function isLongPressedName(name, typed) {
  let i = 0;
  for (let j = 0; j < typed.length; j++) {
    const letter = typed[j];
    const repeats = j > 0 && typed[j - 1] === letter;
    if (i < name.length && name[i] === letter) {
      i++;
    } else if (!repeats) {
      return false;
    }
  }
  return i === name.length;
}
