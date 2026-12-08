function largestWordCount(messages, senders) {
  const counts = new Map();
  for (let i = 0; i < messages.length; i++) {
    const words = messages[i].split(" ").length;
    counts.set(senders[i], (counts.get(senders[i]) || 0) + words);
  }
  let best = null;
  let bestCount = -1;
  for (const [name, words] of counts) {
    if (words > bestCount || (words === bestCount && name > best)) {
      best = name;
      bestCount = words;
    }
  }
  return best;
}
