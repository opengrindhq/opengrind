class Node {
  constructor() {
    this.next = new Map();
    this.best = []; // the best three stored sentences that start with this node's letters
  }
}

class AutocompleteSystem {
  constructor(sentences, times) {
    this.counts = new Map();
    this.root = new Node();
    this.typed = "";
    this.node = this.root; // where the typed text leads, or null when no stored sentence starts with it
    for (let i = 0; i < sentences.length; i++) this.add(sentences[i], times[i]);
  }

  add(sentence, extra) {
    this.counts.set(sentence, (this.counts.get(sentence) || 0) + extra);
    let node = this.root;
    // Only this sentence's count changed, so only the lists on its own path can change.
    for (const ch of sentence) {
      if (!node.next.has(ch)) node.next.set(ch, new Node());
      node = node.next.get(ch);
      const best = node.best.filter((s) => s !== sentence);
      best.push(sentence);
      best.sort((a, b) => {
        const byCount = this.counts.get(b) - this.counts.get(a);
        if (byCount !== 0) return byCount;
        return a < b ? -1 : a > b ? 1 : 0;
      });
      node.best = best.slice(0, 3);
    }
  }

  input(c) {
    if (c === "#") {
      this.add(this.typed, 1);
      this.typed = "";
      this.node = this.root;
      return [];
    }
    this.typed += c;
    if (this.node !== null) this.node = this.node.next.get(c) || null;
    if (this.node === null) return [];
    return [...this.node.best];
  }
}
