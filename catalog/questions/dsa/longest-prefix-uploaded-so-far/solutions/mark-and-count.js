class UploadPrefix {
    constructor(n) {
        this.n = n;
        this.uploaded = new Array(n + 2).fill(false);
        this.prefix = 0;  // the answer so far; it never goes back
    }

    upload(video) {
        this.uploaded[video] = true;
    }

    longest() {
        // Only the video just past the prefix can extend it, and each video is passed once.
        while (this.prefix < this.n && this.uploaded[this.prefix + 1]) this.prefix++;
        return this.prefix;
    }
}
