class SplitIterator {
    constructor(text, delimiter) {
        this.text = text;
        this.delimiter = delimiter;
        this.pos = 0;
        this.finished = false;
    }

    hasNext() {
        return !this.finished;
    }

    next() {
        const end = this.text.indexOf(this.delimiter, this.pos);
        if (end === -1) {
            this.finished = true;
            return this.text.substring(this.pos);
        }
        const piece = this.text.substring(this.pos, end);
        this.pos = end + 1;
        return piece;
    }
}
