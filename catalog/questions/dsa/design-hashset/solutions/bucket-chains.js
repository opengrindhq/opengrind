const BUCKETS = 1000;

class MyHashSet {
  constructor() {
    this.buckets = Array.from({ length: BUCKETS }, () => []);
  }

  add(key) {
    const slot = key % BUCKETS;
    const bucket = this.buckets[slot];
    const missing = !bucket.includes(key);
    if (missing) bucket.push(key);
  }

  remove(key) {
    const slot = key % BUCKETS;
    const bucket = this.buckets[slot];
    const present = bucket.includes(key);
    if (present) bucket.splice(bucket.indexOf(key), 1);
  }

  contains(key) {
    const slot = key % BUCKETS;
    const bucket = this.buckets[slot];
    return bucket.includes(key);
  }
}
