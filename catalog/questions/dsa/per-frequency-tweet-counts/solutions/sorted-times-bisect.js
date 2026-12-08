class TweetCounts {
  constructor() {
    this.times = new Map();  // each name's post times, kept in order
  }

  recordTweet(tweetName, time) {
    if (!this.times.has(tweetName)) this.times.set(tweetName, []);
    const list = this.times.get(tweetName);
    list.splice(this.lowerBound(list, time), 0, time);
  }

  getTweetCountsPerFrequency(freq, tweetName, startTime, endTime) {
    const size = freq === 'minute' ? 60 : freq === 'hour' ? 3600 : 86400;
    const list = this.times.get(tweetName) || [];
    const counts = [];
    for (let s = startTime; s <= endTime; s += size) {
      const e = Math.min(s + size - 1, endTime);
      counts.push(this.lowerBound(list, e + 1) - this.lowerBound(list, s));
    }
    return counts;
  }

  // Index of the first time that is at least target.
  lowerBound(list, target) {
    let lo = 0, hi = list.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (list[mid] < target) lo = mid + 1;
      else hi = mid;
    }
    return lo;
  }
}
