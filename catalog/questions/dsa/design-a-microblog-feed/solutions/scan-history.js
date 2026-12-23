class Microblog {
    constructor() {
        this.history = [];        // [post id, author] in publishing order
        this.follows = new Map(); // user id -> Set of followed user ids
    }

    publishPost(userId, postId) {
        this.history.push([postId, userId]);
    }

    getFeed(userId) {
        const wanted = new Set(this.follows.get(userId) || []);
        wanted.add(userId);
        const feed = [];
        for (let i = this.history.length - 1; i >= 0; i--) { // from the newest post back
            const [postId, author] = this.history[i];
            if (wanted.has(author)) {
                feed.push(postId);
                if (feed.length === 10) break;
            }
        }
        return feed;
    }

    follow(followerId, followeeId) {
        if (!this.follows.has(followerId)) this.follows.set(followerId, new Set());
        this.follows.get(followerId).add(followeeId);
    }

    unfollow(followerId, followeeId) {
        if (this.follows.has(followerId)) this.follows.get(followerId).delete(followeeId);
    }
}
