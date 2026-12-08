class TextEditor {
  constructor() {
    this.left = [];   // letters before the cursor, nearest last
    this.right = [];  // letters after the cursor, nearest last
  }

  addText(text) {
    for (const c of text) this.left.push(c);
  }

  deleteText(k) {
    const count = Math.min(k, this.left.length);
    this.left.length -= count;
    return count;
  }

  cursorLeft(k) {
    for (let i = 0; i < k && this.left.length > 0; i++) this.right.push(this.left.pop());
    return this.recent();
  }

  cursorRight(k) {
    for (let i = 0; i < k && this.right.length > 0; i++) this.left.push(this.right.pop());
    return this.recent();
  }

  recent() {
    return this.left.slice(-10).join("");
  }
}
