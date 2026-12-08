/** The one hash function, the same in both languages, so tests agree on where a key goes. */
class Hashing {
    static int of(String key) {
        int hash = 0;
        for (int i = 0; i < key.length(); i++) {
            hash = (hash * 31 + key.charAt(i)) & 0x7fffffff;
        }
        return hash;
    }
}
