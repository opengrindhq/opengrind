class FileSharing {
    constructor(m) {
        this.owned = new Map(); // user ID -> the chunks that user owns
    }

    join(ownedChunks) {
        let userId = 1;
        while (this.owned.has(userId)) {
            userId++;
        }
        this.owned.set(userId, new Set(ownedChunks));
        return userId;
    }

    leave(userId) {
        this.owned.delete(userId);
    }

    request(userId, chunkId) {
        // Read the owners before adding the user who asks.
        const holders = [];
        for (const [user, chunks] of this.owned) {
            if (chunks.has(chunkId)) {
                holders.push(user);
            }
        }
        holders.sort((a, b) => a - b);
        if (holders.length > 0) {
            this.owned.get(userId).add(chunkId);
        }
        return holders;
    }
}
