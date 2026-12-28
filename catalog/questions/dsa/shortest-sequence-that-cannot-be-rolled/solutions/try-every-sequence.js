function shortestMissingSequence(rolls, k) {
  let length = 1;
  while (true) {
    const seq = new Array(length).fill(1);
    do {
      const taken = takeInOrder(rolls, seq);
      if (taken.length < length) return length;
    } while (nextSequence(seq, k));
    length++;
  }
}

// The positions that give seq's faces, each at its first chance. Stops short if a face runs out.
function takeInOrder(rolls, seq) {
  const taken = [];
  for (let i = 0; i < rolls.length; i++) {
    if (rolls[i] === seq[taken.length]) {
      taken.push(i);
      if (taken.length === seq.length) break;
    }
  }
  return taken;
}

// Counts seq up by one, like a number whose digits run from 1 to k. False after the last one.
function nextSequence(seq, k) {
  for (let place = seq.length - 1; place >= 0; place--) {
    if (seq[place] < k) {
      seq[place]++;
      return true;
    }
    seq[place] = 1;
  }
  return false;
}
