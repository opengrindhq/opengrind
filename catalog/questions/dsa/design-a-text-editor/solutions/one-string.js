class TextEditor {
  constructor() {
    this.text = "";
    this.cursor = 0;  // how many letters are before the cursor
  }

  addText(text) {
    const before = this.text.slice(0, this.cursor);
    const after = this.text.slice(this.cursor);
    this.text = before + text + after;
    const end = this.cursor + text.length;  // where the new letters stop
    this.cursor = end;
  }

  deleteText(k) {
    const count = Math.min(k, this.cursor);
    const before = this.text.slice(0, this.cursor - count);
    const after = this.text.slice(this.cursor);
    this.text = before + after;
    this.cursor -= count;
    return count;
  }

  cursorLeft(k) {
    this.cursor = Math.max(0, this.cursor - k);
    return this.recent();
  }

  cursorRight(k) {
    this.cursor = Math.min(this.text.length, this.cursor + k);
    return this.recent();
  }

  recent() {
    return this.text.slice(Math.max(0, this.cursor - 10), this.cursor);
  }
}
