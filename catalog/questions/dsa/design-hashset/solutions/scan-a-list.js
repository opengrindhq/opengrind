class MyHashSet {
  constructor() {
    this.keys = [];
  }

  add(key) {
    const missing = !this.keys.includes(key);
    if (missing) this.keys.push(key);
  }

  remove(key) {
    const present = this.keys.includes(key);
    if (present) this.keys.splice(this.keys.indexOf(key), 1);
  }

  contains(key) {
    return this.keys.includes(key);
  }
}
