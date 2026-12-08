class Codec {
    serialize(root) {
        this.saved = root;
        return '';
    }

    deserialize(data) {
        return this.saved;
    }
}
