class TweetCounts {
  constructor() {
    this.posts = [];  // [tweet name, time] in the order they were recorded
  }

  recordTweet(tweetName, time) {
    this.posts.push([tweetName, time]);
  }

  getTweetCountsPerFrequency(freq, tweetName, startTime, endTime) {
    const size = freq === 'minute' ? 60 : freq === 'hour' ? 3600 : 86400;
    const counts = [];
    for (let chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
      const chunkEnd = Math.min(chunkStart + size - 1, endTime);
      const inside = this.posts.filter(([name, t]) => name === tweetName && chunkStart <= t && t <= chunkEnd);
      counts.push(inside.length);
    }
    return counts;
  }
}
