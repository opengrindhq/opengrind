class UploadPrefix {
    constructor(n) {
        this.n = n;
        this.uploaded = new Set();
    }

    upload(video) {
        this.uploaded.add(video);
    }

    longest() {
        let i = 0;
        while (i < this.n && this.uploaded.has(i + 1)) i++;
        return i;
    }
}
