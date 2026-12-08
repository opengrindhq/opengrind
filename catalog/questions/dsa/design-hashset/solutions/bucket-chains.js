class MyHashSet {
  constructor() {
    this.buckets = Array.from({ length: 1000 }, () => []);
  }

  add(key) {
    const bucket = this.buckets[key % 1000];
    if (!bucket.includes(key)) bucket.push(key);
  }

  remove(key) {
    const bucket = this.buckets[key % 1000];
    const i = bucket.indexOf(key);
    if (i !== -1) bucket.splice(i, 1);
  }

  contains(key) {
    return this.buckets[key % 1000].includes(key);
  }
}
