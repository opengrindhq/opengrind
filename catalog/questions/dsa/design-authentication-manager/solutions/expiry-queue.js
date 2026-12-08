class AuthenticationManager {
    /**
     * @param {number} timeToLive
     */
    constructor(timeToLive) {
        this.timeToLive = timeToLive;
        this.expiry = new Map();  // token id -> expiry time, for tokens still in the store
        this.order = [];  // [token id, expiry] pairs in the order their expiries were set
        this.front = 0;  // index of the first pair not yet taken off; avoids shifting the array
    }

    remember(tokenId, currentTime) {
        const expires = currentTime + this.timeToLive;
        this.expiry.set(tokenId, expires);
        this.order.push([tokenId, expires]);
    }

    purge(currentTime) {
        while (this.front < this.order.length && this.order[this.front][1] <= currentTime) {
            const [token, expires] = this.order[this.front++];
            // A pair left over from an earlier renewal no longer matches the map, so it is skipped.
            if (this.expiry.get(token) === expires) this.expiry.delete(token);
        }
    }

    /**
     * @param {string} tokenId
     * @param {number} currentTime
     * @return {void}
     */
    generate(tokenId, currentTime) {
        this.remember(tokenId, currentTime);
    }

    /**
     * @param {string} tokenId
     * @param {number} currentTime
     * @return {void}
     */
    renew(tokenId, currentTime) {
        this.purge(currentTime);
        if (this.expiry.has(tokenId)) this.remember(tokenId, currentTime);
    }

    /**
     * @param {number} currentTime
     * @return {number}
     */
    countUnexpiredTokens(currentTime) {
        this.purge(currentTime);
        return this.expiry.size;
    }
}
