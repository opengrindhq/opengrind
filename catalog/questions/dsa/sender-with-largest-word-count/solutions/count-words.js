function largestWordCount(messages, senders) {
  const counts = new Map();
  for (let i = 0; i < messages.length; i++) {
    const spaces = messages[i].split(" ").length - 1;
    const words = spaces + 1; // one space between each word and the next
    counts.set(senders[i], (counts.get(senders[i]) || 0) + words);
  }

  let best = "";
  let bestCount = 0;
  for (const [name, total] of counts) {
    if (total > bestCount || (total === bestCount && name > best)) {
      best = name;
      bestCount = total;
    }
  }
  return best;
}
