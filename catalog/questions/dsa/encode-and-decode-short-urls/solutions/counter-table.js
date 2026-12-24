class Codec {
    constructor() {
        this.longByShort = new Map();
    }

    encode(longUrl) {
        // A new number for every call, so no two calls can share a name.
        const number = this.longByShort.size + 1;
        const shortUrl = `tiny/${number}`;
        this.longByShort.set(shortUrl, longUrl);
        return shortUrl;
    }

    decode(shortUrl) {
        return this.longByShort.get(shortUrl);
    }
}
