class TweetCounts {
  constructor() {
    this.times = new Map();  // each name's post times, kept in order
  }

  recordTweet(tweetName, time) {
    if (!this.times.has(tweetName)) this.times.set(tweetName, []);
    const list = this.times.get(tweetName);
    const place = this.lowerBound(list, time);  // how many times are earlier
    list.splice(place, 0, time);
  }

  getTweetCountsPerFrequency(freq, tweetName, startTime, endTime) {
    const size = freq === 'minute' ? 60 : freq === 'hour' ? 3600 : 86400;
    const list = this.times.get(tweetName) || [];
    const counts = [];
    for (let chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
      const chunkEnd = Math.min(chunkStart + size - 1, endTime);
      const first = this.lowerBound(list, chunkStart);    // the first time in the chunk or later
      const after = this.lowerBound(list, chunkEnd + 1);  // the first time after the chunk
      const count = after - first;
      counts.push(count);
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
