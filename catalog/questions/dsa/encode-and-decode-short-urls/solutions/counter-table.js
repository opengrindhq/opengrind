class Codec {
    constructor() {
        this.longByShort = new Map();
    }

    encode(longUrl) {
        // A new name for every URL, so no two URLs can share one.
        const shortUrl = `tiny/${this.longByShort.size + 1}`;
        this.longByShort.set(shortUrl, longUrl);
        return shortUrl;
    }

    decode(shortUrl) {
        return this.longByShort.get(shortUrl);
    }
}
