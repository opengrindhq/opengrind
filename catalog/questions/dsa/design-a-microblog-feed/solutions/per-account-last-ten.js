class Microblog {
    constructor() {
        this.clock = 0;
        this.posts = new Map();   // user id -> [[clock, post id], ...], oldest first
        this.follows = new Map(); // user id -> Set of followed user ids
    }

    publishPost(userId, postId) {
        this.clock += 1;
        if (!this.posts.has(userId)) this.posts.set(userId, []);
        this.posts.get(userId).push([this.clock, postId]);
    }

    getFeed(userId) {
        const sources = new Set(this.follows.get(userId) || []);
        sources.add(userId);
        const candidates = [];
        for (const source of sources) {
            const own = this.posts.get(source) || [];
            candidates.push(...own.slice(-10));
        }
        candidates.sort((a, b) => b[0] - a[0]);
        return candidates.slice(0, 10).map(([, postId]) => postId);
    }

    follow(followerId, followeeId) {
        if (!this.follows.has(followerId)) this.follows.set(followerId, new Set());
        this.follows.get(followerId).add(followeeId);
    }

    unfollow(followerId, followeeId) {
        if (this.follows.has(followerId)) this.follows.get(followerId).delete(followeeId);
    }
}
